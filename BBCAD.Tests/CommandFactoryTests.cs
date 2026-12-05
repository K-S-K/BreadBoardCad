using System.Xml.Linq;

using BBCAD.Cmnd;
using BBCAD.Cmnd.Common;
using Assert = NUnit.Framework.Assert;

namespace BBCAD.Tests
{
    [TestClass]
    public class CommandFactoryTests
    {
        private ICommandFactory commandFactory = null!;


        [OneTimeSetUp]
        public void SetUp()
        {
            commandFactory = TestExtensions.CreateCommandFactory();
        }

        [TestCase(CommandType.CreateBoard, @"CREATE BOARD Name = ""board name"" X = 8 Y = 12 Description = ""Board Description"" User = ""0xB800""", @"CREATE BOARD Name = ""board name"" X = 8 Y = 12 Description = ""Board Description"" User = ""0xB800""")]
        [TestCase(CommandType.CreateBoard, @" CREATE  BOARD   Name =  ""board name""  X  =  8   Y  =  12    Description  =  ""Board Description""  User  =  ""0xB800""", @"CREATE BOARD Name = ""board name"" X = 8 Y = 12 Description = ""Board Description"" User = ""0xB800""")]
        [TestCase(CommandType.CreateBoard, @"CREATE BOARD Name=""board name"" X=8 Y=12 Description=""Board Description"" User=""0xB800""", @"CREATE BOARD Name = ""board name"" X = 8 Y = 12 Description = ""Board Description"" User = ""0xB800""")]
        public void CommandFromTextCommandTest(CommandType type, string txtInput, string txtExpected)
        {
            ICommand? cmnd = commandFactory.ParseStatement(txtInput);
            Assert.That(cmnd, Is.Not.Null, $"{type.GetType().Name}.{type}");

            string? txtActual = cmnd?.ToString();
            Assert.That(txtActual, Is.EqualTo(txtExpected), "TXT parsing result is different from the expected one");
        }

        [TestCase(@"<Command type=""CreateBoard"" Name=""board name"" X=""8"" Y=""12"" />")]
        public void CommandFromXmlCommandTest(string txtExpectd)
        {
            XElement xe = XElement.Parse(txtExpectd);
            ICommand? cmnd = commandFactory.DeserializeStatement(xe);

            string txtActual = cmnd.XML.ToString();
            Assert.That(txtActual, Is.EqualTo(txtExpectd), "XML deserialization result is different from the expected one");
        }


        [TestCase(CommandType.CreateBoard, @"CREATE BOARD Name = ""board name"" X = 8 Y = 12 Description = ""Board Description"" User = ""0xB800""")]
        public void CommandTransferObjectTest(CommandType type, string txtInput)
        {
            ICommand? cmnd = commandFactory.ParseStatement(txtInput);
            Assert.That(cmnd, Is.Not.Null, $"{type.GetType().Name}.{type}");

            XElement xeCmd = cmnd.XML;
            CommandTransferObject? o1 = CommandTransferObject.FromXml(xeCmd);
            Assert.That(o1, Is.Not.Null);

            XElement? xeO1 = o1?.ToXml();
            CommandTransferObject? o2 = CommandTransferObject.FromXml(xeO1);
            Assert.That(o1, Is.Not.Null);
            XElement? xeO2 = o2?.ToXml();

            ICommand? cmnd2 = commandFactory.DeserializeStatement(xeO2);
            Assert.That(cmnd2, Is.Not.Null);

            string? txtActual = cmnd2?.ToString();
            Assert.That(txtActual, Is.EqualTo(txtInput));
        }
    }
}
