using System;
using System.IO;
using NUnit.Framework;

namespace MonoDevelop.Ide
{
	[TestFixture]
	public class UnitySolutionFinderTests
	{
		string root;
		string script;

		[SetUp]
		public void SetUp ()
		{
			root = Path.Combine (Path.GetTempPath (), "Unity Finder " + Guid.NewGuid ().ToString ("N"));
			Directory.CreateDirectory (Path.Combine (root, "Assets", "Scripts"));
			Directory.CreateDirectory (Path.Combine (root, "ProjectSettings"));
			File.WriteAllText (Path.Combine (root, "ProjectSettings", "ProjectVersion.txt"), "m_EditorVersion: 2018.1.0f2\n");
			script = Path.Combine (root, "Assets", "Scripts", "Player.cs");
			File.WriteAllText (script, "class Player {}\n");
		}

		[TearDown]
		public void TearDown ()
		{
			Directory.Delete (root, true);
		}

		[Test]
		public void FindsConventionalSolutionForNestedScript ()
		{
			var solution = Path.Combine (root, new DirectoryInfo (root).Name + ".sln");
			File.WriteAllText (solution, "");
			File.WriteAllText (Path.Combine (root, "Other.sln"), "");
			Assert.AreEqual (solution, UnitySolutionFinder.FindForScript (script));
		}

		[Test]
		public void FindsOnlySolutionEvenIfNamedDifferently ()
		{
			var solution = Path.Combine (root, "Game.sln");
			File.WriteAllText (solution, "");
			Assert.AreEqual (solution, UnitySolutionFinder.FindForScript (script));
		}

		[Test]
		public void DoesNotGuessBetweenMultipleSolutions ()
		{
			File.WriteAllText (Path.Combine (root, "First.sln"), "");
			File.WriteAllText (Path.Combine (root, "Second.sln"), "");
			Assert.IsNull (UnitySolutionFinder.FindForScript (script));
		}

		[Test]
		public void RequiresUnityProjectMarkerAndSolution ()
		{
			Assert.IsNull (UnitySolutionFinder.FindForScript (script));
			File.WriteAllText (Path.Combine (root, "Game.sln"), "");
			File.Delete (Path.Combine (root, "ProjectSettings", "ProjectVersion.txt"));
			Assert.IsNull (UnitySolutionFinder.FindForScript (script));
		}

		[Test]
		public void IgnoresMissingFilesOtherExtensionsAndFilesOutsideAssets ()
		{
			File.WriteAllText (Path.Combine (root, "Game.sln"), "");
			var outside = Path.Combine (root, "Outside.cs");
			var other = Path.Combine (root, "Assets", "Notes.txt");
			File.WriteAllText (outside, "");
			File.WriteAllText (other, "");
			Assert.IsNull (UnitySolutionFinder.FindForScript (outside));
			Assert.IsNull (UnitySolutionFinder.FindForScript (other));
			Assert.IsNull (UnitySolutionFinder.FindForScript (Path.Combine (root, "Assets", "Missing.cs")));
			Assert.IsNull (UnitySolutionFinder.FindForScript (null));
		}
	}
}
