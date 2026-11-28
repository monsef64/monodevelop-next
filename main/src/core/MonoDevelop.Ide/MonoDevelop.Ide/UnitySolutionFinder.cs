// Copyright (c) 2026 MonoDevelop contributors
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.

using System;
using System.IO;

namespace MonoDevelop.Ide
{
	// Unity opens individual scripts in its external editor. When possible, open
	// the generated solution first so the script has its project references.
	internal static class UnitySolutionFinder
	{
		internal static string FindForScript (string scriptPath)
		{
			if (string.IsNullOrEmpty (scriptPath))
				return null;

			try {
				if (!string.Equals (Path.GetExtension (scriptPath), ".cs", StringComparison.OrdinalIgnoreCase) ||
				    !File.Exists (scriptPath))
					return null;

				var directory = new DirectoryInfo (Path.GetDirectoryName (Path.GetFullPath (scriptPath)));
				while (directory != null) {
					if (directory.Name == "Assets" && directory.Parent != null) {
						var root = directory.Parent;
						if (File.Exists (Path.Combine (root.FullName, "ProjectSettings", "ProjectVersion.txt")))
							return FindSolution (root);
					}
					directory = directory.Parent;
				}
			} catch (IOException) {
				// A script can still be opened normally if project discovery fails.
			} catch (UnauthorizedAccessException) {
			} catch (ArgumentException) {
			} catch (NotSupportedException) {
			}
			return null;
		}

		static string FindSolution (DirectoryInfo root)
		{
			var conventional = Path.Combine (root.FullName, root.Name + ".sln");
			if (File.Exists (conventional))
				return conventional;

			// Do not guess if the user has more than one differently named solution.
			var solutions = Directory.GetFiles (root.FullName, "*.sln", SearchOption.TopDirectoryOnly);
			return solutions.Length == 1 ? solutions [0] : null;
		}
	}
}
