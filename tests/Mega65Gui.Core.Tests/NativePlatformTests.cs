using Mega65Gui.Core.Device;

namespace Mega65Gui.Core.Tests;

public class NativePlatformTests
{
    [Fact]
    public void LinuxResolvesRelativeDeviceLinkInsideTtyLink()
    {
        if (!OperatingSystem.IsLinux()) return;
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var usb = root.CreateSubdirectory("devices/usb");
            var channel = usb.CreateSubdirectory("interface");
            var tty = channel.CreateSubdirectory("ttyUSB1/tty/ttyUSB1");
            File.WriteAllText(Path.Combine(usb.FullName, "idVendor"), "0403");
            File.WriteAllText(Path.Combine(usb.FullName, "idProduct"), "6010");
            File.WriteAllText(Path.Combine(channel.FullName, "bInterfaceNumber"), "01");
            Directory.CreateSymbolicLink(Path.Combine(root.FullName, "ttyUSB1"), tty.FullName);
            Directory.CreateSymbolicLink(Path.Combine(tty.FullName, "device"), "../../../ttyUSB1");
            Assert.True(SerialPorts.LinuxPort("/dev/ttyUSB1", root.FullName).SecondInterface);
        }
        finally { root.Delete(true); }
    }

    [Fact]
    public void LinuxPrefersSerialChannelEvenIfJtagHasHigherNumber()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            SerialPortInfo Channel(string port, string channel)
            {
                var usb = root.CreateSubdirectory(port);
                File.WriteAllText(Path.Combine(usb.FullName, "idVendor"), "0403\n");
                File.WriteAllText(Path.Combine(usb.FullName, "idProduct"), "6010\n");
                File.WriteAllText(Path.Combine(usb.CreateSubdirectory("device").FullName, "bInterfaceNumber"), channel);
                return SerialPorts.LinuxPort("/dev/" + port, root.FullName);
            }
            var serial = Channel("ttyUSB0", "01");
            var jtag = Channel("ttyUSB1", "00");
            Assert.Equal(PortKind.Mega65Adapter, serial.Kind);
            Assert.True(serial.SecondInterface);
            Assert.False(jtag.SecondInterface);
            Assert.Equal(serial.Name, SerialPorts.Preferred([serial, jtag]));
            Assert.Null(SerialPorts.Preferred([SerialPorts.LinuxPort("/dev/ttyS0", root.FullName)]));
            Assert.Equal(PortKind.Unknown, SerialPorts.LinuxPort("/dev/ttyUSB9", root.FullName).Kind);
        }
        finally { root.Delete(true); }
    }
}
