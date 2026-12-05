using System.Xml.Linq;

using BBCAD.Cmnd;
using BBCAD.Core;
using BBCAD.Data;
using BBCAD.Itself;
using BBCAD.Cmnd.Common;
using BBCAD.Cmnd.Commands;

using Assert = NUnit.Framework.Assert;

namespace BBCAD.Tests.BehaviorTests
{
    [TestFixture]
    public class E2EBehaviorTests
    {
        private ServiceProvider _serviceProvider = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            _serviceProvider = TestExtensions.CreateCadCoreBehavior();
        }

        [Test]
        public void ScriptProcessorParseTest()
        {
            IBehavior? behavior = _serviceProvider.GetService<IBehavior>();
            Assert.That(behavior, Is.Not.Null);

            IScriptProcessor? scriptProcessor = _serviceProvider.GetService<IScriptProcessor>();
            Assert.That(behavior, Is.Not.Null);

            IBoardStorage? boardStorage = _serviceProvider.GetService<IBoardStorage>();
            Assert.That(boardStorage, Is.Not.Null);

            string script = Resources.Script_01_CRC;
            ICommandBatch? batch = scriptProcessor?.ExtractCommands(script);
            Assert.That(batch, Is.Not.Null);

            Board? board = behavior?.ExecuteComandBatch(batch);
            Assert.That(board, Is.Not.Null);

            XElement xeBoard = XElement.Parse(Resources.Board_01_CRC);
            xeBoard.Element(nameof(board.Id)).Value = board.Id.ToString().ToUpper();
            string strActual = board.XML.ToString();
            string strExpctd = xeBoard.ToString();
            Assert.That(strActual, Is.EqualTo(strExpctd));
        }

        [Test]
        public void ExecuteComandTest()
        {
            IBehavior? behavior = _serviceProvider.GetService<IBehavior>();
            Assert.That(behavior, Is.Not.Null);

            IScriptProcessor? scriptProcessor = _serviceProvider.GetService<IScriptProcessor>();
            Assert.That(behavior, Is.Not.Null);

            IBoardStorage? boardStorage = _serviceProvider.GetService<IBoardStorage>();
            Assert.That(boardStorage, Is.Not.Null);

            string script = Resources.Script_01_CRC;
            ICommandBatch? batch = scriptProcessor?.ExtractCommands(script);
            Assert.That(batch, Is.Not.Null);

            var cmndCrt = batch?.Commands
                .Where(x => x.CmndType == CommandType.CreateBoard).Single() as CreateBoardCommand;
            Assert.That(cmndCrt, Is.Not.Null);

            var cmndRsz = batch?.Commands
                .Where(x => x.CmndType == CommandType.ResizeBoard).Single() as ResizeBoardCommand;
            Assert.That(cmndRsz, Is.Not.Null);

            Board? board1 = behavior?.ExecuteComand(cmndCrt);
            Assert.That(board1, Is.Not.Null);
            Assert.That(cmndCrt.Name.Value, Is.EqualTo(board1.Name));
            Assert.That(cmndCrt.Description.Value, Is.EqualTo(board1.Description));
            Assert.That(cmndCrt.X.Value, Is.EqualTo(board1.SizeX));
            Assert.That(cmndCrt.Y.Value, Is.EqualTo(board1.SizeY));

            // Propagate new board Id to the next command
            XElement? xeCmndRsz = cmndRsz?.XML;
            Assert.That(xeCmndRsz, Is.Not.Null);
            xeCmndRsz.SetAttributeValue("Id", board1.Id);
            cmndRsz.XML = xeCmndRsz;

            Board? board2 = behavior?.ExecuteComand(cmndRsz);
            Assert.That(board2, Is.Not.Null);
            Assert.That(cmndCrt.Name.Value, Is.EqualTo(board2.Name));
            Assert.That(cmndRsz.X.Value, Is.EqualTo(board2.SizeX));
            Assert.That(cmndRsz.Y.Value, Is.EqualTo(board2.SizeY));
        }

        [Test]
        public void BoardStorageTest()
        {
            IBoardStorage? boardStorage = _serviceProvider.GetService<IBoardStorage>();
            Assert.That(boardStorage, Is.Not.Null);

            ICommandFactory? commandFactory = _serviceProvider.GetService<ICommandFactory>();
            Assert.That(commandFactory, Is.Not.Null);

            IBehavior? behavior = _serviceProvider.GetService<IBehavior>();
            Assert.That(behavior, Is.Not.Null);

            Guid u1 = Guid.NewGuid();
            Guid u2 = Guid.NewGuid();

            string txtBoard1 = $"CREATE BOARD Name = \"B1\" X = 8 Y = 12 User = \"{u1}\"\"";
            string txtBoard2 = $"CREATE BOARD Name = \"B2\" X = 8 Y = 12 User = \"{u2}\"\"";

            ICommand? cmnd1 = commandFactory?.ParseStatement(txtBoard1);
            ICommand? cmnd2 = commandFactory?.ParseStatement(txtBoard2);
            Assert.That(cmnd1, Is.Not.Null);
            Assert.That(cmnd2, Is.Not.Null);

            Board? boardIn11 = behavior?.ExecuteComand(cmnd1);
            Board? boardIn12 = behavior?.ExecuteComand(cmnd1);
            Board? boardIn21 = behavior?.ExecuteComand(cmnd2);
            Board? boardIn22 = behavior?.ExecuteComand(cmnd2);

            Assert.That(boardIn11, Is.Not.Null);
            Assert.That(boardIn12, Is.Not.Null);
            Assert.That(boardIn21, Is.Not.Null);
            Assert.That(boardIn22, Is.Not.Null);

            Assert.That(boardIn11?.User, Is.EqualTo(u1));
            Assert.That(boardIn12?.User, Is.EqualTo(u1));
            Assert.That(boardIn21?.User, Is.EqualTo(u2));
            Assert.That(boardIn22?.User, Is.EqualTo(u2));

            IEnumerable<Board>? boards1 = boardStorage?.GetBoards(u1);
            IEnumerable<Board>? boards2 = boardStorage?.GetBoards(u2);

            Assert.That(boards1, Is.Not.Null);
            Assert.That(boards2, Is.Not.Null);

            Assert.That(boards1?.Count(), Is.EqualTo(2));
            Assert.That(boards2?.Count(), Is.EqualTo(2));

            Assert.That(boards1?.Where(x => x.User == u1).Count(), Is.EqualTo(2));
            Assert.That(boards2?.Where(x => x.User == u2).Count(), Is.EqualTo(2));

            Assert.That(boards1?.Select(x => x.Id).Distinct().Count(), Is.EqualTo(2));
            Assert.That(boards2?.Select(x => x.Id).Distinct().Count(), Is.EqualTo(2));

            Board? boardOut11 = boardStorage?.GetBoard(boardIn11.Id);
            Board? boardOut12 = boardStorage?.GetBoard(boardIn12.Id);
            Board? boardOut21 = boardStorage?.GetBoard(boardIn21.Id);
            Board? boardOut22 = boardStorage?.GetBoard(boardIn22.Id);

            Assert.That(boardOut11, Is.Not.Null);
            Assert.That(boardOut12, Is.Not.Null);
            Assert.That(boardOut21, Is.Not.Null);
            Assert.That(boardOut22, Is.Not.Null);

            Assert.That(boardOut11?.XML.ToString(), Is.EqualTo(boardIn11?.XML.ToString()));
            Assert.That(boardOut12?.XML.ToString(), Is.EqualTo(boardIn12?.XML.ToString()));
            Assert.That(boardOut21?.XML.ToString(), Is.EqualTo(boardIn21?.XML.ToString()));
            Assert.That(boardOut22?.XML.ToString(), Is.EqualTo(boardIn22?.XML.ToString()));
        }

        [Test]
        public void BoardSerializationTest()
        {
            // TODO: Move it to board test

            Board board = Board.Sample;

            string strExpctd = board.XML.ToString();
            string strActual = new Board(board.XML).XML.ToString();

            Assert.That(strActual, Is.EqualTo(strExpctd));
        }
    }
}
