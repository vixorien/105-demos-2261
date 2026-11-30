// Chris Cascioli
// 11/30/26
// Demo of various File I/O options

namespace FileIODemo
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Basic IO helper functions
			string file = "..\\..\\..\\file.txt";
			string data = "This is my data\nAnother line\nYet again";

			// Write the data
			File.WriteAllText(file, data);

			// Read and print
			string fromFile = File.ReadAllText(file);
			Console.WriteLine(fromFile);

			Console.WriteLine();
			Console.WriteLine("=== File Stream ===");

			string streamFile = "..\\..\\..\\StreamFile.txt";
			WriteWithStream(streamFile);
			ReadFromStream(streamFile);


			Console.WriteLine();
			Console.WriteLine("All done!");

			Console.WriteLine();
			Console.WriteLine("=== Testing finally block ===");
			TestFinallyBlock();
		}

		/// <summary>
		/// Example of a finally block that is guaranteed
		/// to run regardless of how the try and/or catch exits
		/// </summary>
		public static void TestFinallyBlock()
		{
			try
			{
				Console.WriteLine("I'm in the try");
				return;
			}
			catch (Exception e)
			{
				Console.WriteLine("I'm in the catch: " + e.Message);
			}
			finally
			{
				Console.WriteLine("I'm in the finally");
			}
		}

		/// <summary>
		/// Writes text to the specified file
		/// </summary>
		/// <param name="file">File for writing</param>
		public static void WriteWithStream(string file)
		{
			// Create the variable in the method's scope
			StreamWriter output = null!;

			try
			{
				// Create the stream writer for text file output
				output = new StreamWriter(file);

				// Write some data
				for (int i = 0; i < 3; i++)
				{
					output.WriteLine("Line one");
					output.WriteLine("Line two");
					output.WriteLine("Line three");
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("Error writing to file: " + e.Message);
			}
			finally
			{
				// Close the stream (and flushes the data
				// so that it actually gets written)
				if (output != null)
					output.Close();
			}
		}

		/// <summary>
		/// Reads a file using a file stream
		/// </summary>
		/// <param name="file">File to read</param>
		public static void ReadFromStream(string file)
		{
			// Stream reader declaration
			StreamReader input = null!;

			try
			{
				// Create the reader (which opens the file)
				input = new StreamReader(file);

				// Read from the file
				string line = null!;
				while ((line = input.ReadLine()!) != null)
				{
					Console.WriteLine(line);
				}

			}
			catch (Exception e)
			{
				Console.WriteLine("Error reading file: " + e.Message);
			}
			finally
			{
				if (input != null)
					input.Close();
			}
		}
	}
}
