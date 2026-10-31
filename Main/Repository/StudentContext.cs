using System.IO;
using Microsoft.Data.Sqlite;
using Main.Utils;
using Dapper;

namespace Main.Repository;

public class StudentContext
{
	public string DbPath { get; }
	private readonly string _connectionString;

	public StudentContext()
	{
		if (!Directory.Exists(Constants.DataPath)) Directory.CreateDirectory(Constants.DataPath);
		DbPath = Path.Join(Constants.DataPath, "BlueArchive.db");
		_connectionString = $"Data Source={DbPath}";
		InitializeDatabase();
	}

	public SqliteConnection CreateConnection()
	{
		return new SqliteConnection(_connectionString);
	}

	private void InitializeDatabase()
	{
		using var connection = CreateConnection();
		connection.Open();

		const string createTableSql = @"
			CREATE TABLE IF NOT EXISTS students (
				charaName TEXT PRIMARY KEY,
				name TEXT NOT NULL,
				lastName TEXT NOT NULL,
				school TEXT NOT NULL,
				age INTEGER,
				height INTEGER,
				birthday TEXT,
				hobbies TEXT,
				designer TEXT,
				illustrator TEXT,
				voice TEXT NOT NULL,
				releaseDate TEXT NOT NULL,
				skinSet TEXT NOT NULL,
				pageUrl TEXT NOT NULL,
				imageProfileUrl TEXT NOT NULL,
				imageFullUrl TEXT NOT NULL,
				smallImageUrl TEXT NOT NULL,
				audioUrl TEXT NOT NULL,
				createdAt TEXT NOT NULL
			);

			CREATE INDEX IF NOT EXISTS IX_students_charaName ON students (charaName);
		";

		connection.Execute(createTableSql);

		const string migrateSchoolsSql = @"
			UPDATE students 
			SET school = 'red_winter' 
			WHERE school IN ('red&#95;winter', 'red winter') 
			   OR (school = 'other' AND charaName IN (
				'Cherino', 'Cherino_(Hot_Spring)', 'Marina', 'Marina_(Qipao)',
				'Meru', 'Minori', 'Momiji', 'Nodoka', 'Nodoka_(Hot_Spring)',
				'Shigure', 'Shigure_(Hot_Spring)', 'Takane', 'Tomoe', 'Tomoe_(Qipao)', 'Yakumo'
			   ));
		";

		int rowsMigrated = connection.Execute(migrateSchoolsSql);
		if (rowsMigrated > 0)
		{
			MigrateLocalSchoolFolders();
		}
	}

	private static void MigrateLocalSchoolFolders()
	{
		try
		{
			string mediaPath = Constants.MediaPath;
			if (!Directory.Exists(mediaPath)) return;

			string redWinterTarget = Path.Join(mediaPath, "red_winter");
			Directory.CreateDirectory(redWinterTarget);

			string encodedDir = Path.Join(mediaPath, "red&#95;winter");
			if (Directory.Exists(encodedDir))
			{
				foreach (var file in Directory.GetFiles(encodedDir))
				{
					File.Move(file, Path.Join(redWinterTarget, Path.GetFileName(file)), overwrite: true);
				}
				Directory.Delete(encodedDir, recursive: true);
			}

			string oldDir = Path.Join(mediaPath, "red Winter");
			if (Directory.Exists(oldDir))
			{
				foreach (var file in Directory.GetFiles(oldDir))
				{
					string dest = Path.Join(redWinterTarget, Path.GetFileName(file));
					if (!File.Exists(dest)) File.Move(file, dest);
					else File.Delete(file);
				}
				Directory.Delete(oldDir, recursive: true);
			}

			string otherDir = Path.Join(mediaPath, "other");
			if (Directory.Exists(otherDir))
			{
				string[] redWinterStudents =
				[
					"Cherino", "Cherino_(Hot_Spring)", "Marina", "Marina_(Qipao)",
					"Meru", "Minori", "Momiji", "Nodoka", "Nodoka_(Hot_Spring)",
					"Shigure", "Shigure_(Hot_Spring)", "Takane", "Tomoe", "Tomoe_(Qipao)", "Yakumo"
				];

				foreach (var student in redWinterStudents)
				{
					foreach (var file in Directory.GetFiles(otherDir, $"{student}*"))
					{
						File.Move(file, Path.Join(redWinterTarget, Path.GetFileName(file)), overwrite: true);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error migrating local school folders: {ex.Message}");
		}
	}
}
