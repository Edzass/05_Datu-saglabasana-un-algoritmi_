using Godot;
using Godot.Collections;
using System.Collections.Generic;

public partial class SaveManager : Node
{
	private const string ScorePath = "user://score.bin";
	private const string JsonPath = "user://save.json";
	public string SlotPath(int slot) => $"user://slot{slot}.json";
	private const int CurrentVersion = 1;
[Export] public float AutosaveInterval { get; set; } = 10.0f;
private double autosaveTimer = 0.0;

	public bool SlotExists(int slot) => FileAccess.FileExists(SlotPath(slot));

	public void SaveScore(int score)
	{
		using FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Write);
		if (file != null)
		{
			file.Store32((uint)score);
		}
	}

	public int LoadScore()
	{
		if (!FileAccess.FileExists(ScorePath)) return 0;

		using FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Read);
		return file != null ? (int)file.Get32() : 0;
	}

	public void SaveJson(string playerName, int level, int score)
	{
		Dictionary saveData = new()
		{
			["player_name"] = playerName,
			["level"] = level,
			["score"] = score
		};

		string jsonText = Json.Stringify(saveData, "    ");

		using FileAccess file = FileAccess.Open(JsonPath, FileAccess.ModeFlags.Write);
		if (file != null)
		{
			file.StoreString(jsonText);
			GD.Print($"[SaveManager] JSON saglabāts failā {JsonPath}:\n{jsonText}");
		}
	}

	public Dictionary LoadJson()
	{
		if (!FileAccess.FileExists(JsonPath))
		{
			GD.PrintErr($"[SaveManager] Fails {JsonPath} nav atrasts — lietojam noklusējumus.");
			return CreateDefaultData();
		}

		using FileAccess file = FileAccess.Open(JsonPath, FileAccess.ModeFlags.Read);
		if (file == null) return CreateDefaultData();

		string text = file.GetAsText();
		Json json = new();
		Error err = json.Parse(text);

		if (err != Error.Ok)
		{
			GD.PrintErr($"[SaveManager] Bojāts JSON fails (rinda {json.GetErrorLine()}: {json.GetErrorMessage()}) — lietojam noklusējumus!");
			return CreateDefaultData();
		}

		return json.Data.AsGodotDictionary();
	}

	private Dictionary CreateDefaultData()
	{
		return new Dictionary
		{
			["player_name"] = "Viesis",
			["level"] = 1,
			["score"] = 0
		};
	}
	public void SaveSlotData(int slot, Dictionary data)
{
	string path = SlotPath(slot);
	using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
	if (file != null)
	{
		file.StoreString(Json.Stringify(data, "    "));
		GD.Print($"[SaveManager] Saglabāta {slot}. vieta ({path})");
	}
}

public Dictionary LoadSlotData(int slot)
{
	if (!SlotExists(slot)) return new Dictionary();

	using FileAccess file = FileAccess.Open(SlotPath(slot), FileAccess.ModeFlags.Read);
	if (file == null) return new Dictionary();

	Json json = new();
	if (json.Parse(file.GetAsText()) != Error.Ok) return new Dictionary();
	return json.Data.AsGodotDictionary();
}

private readonly List<ISaveable> saveables = new();

public void RegisterSaveable(ISaveable item)
{
	if (item != null && !saveables.Contains(item))
	{
		saveables.Add(item);
	}
}

public void Save(int slot)
{
	Dictionary allData = new();
	foreach (ISaveable item in saveables)
	{
		allData[item.SaveKey] = item.SaveState();
	}
	SaveSlotData(slot, allData);
	allData["version"] = CurrentVersion;
allData["timestamp"] = Time.GetUnixTimeFromSystem();
}

public bool Load(int slot)
{
	Dictionary allData = LoadSlotData(slot);
	if (allData.Count == 0) return false;
	if (!allData.ContainsKey("version") || allData["version"].AsInt32() != CurrentVersion)
{
	GD.PrintErr($"[SaveManager] Nesaderīga faila versija {slot}. vietā (gaidīta v{CurrentVersion}) — ielāde atcelta!");
	return false;
}

	foreach (ISaveable item in saveables)
	{
		if (allData.ContainsKey(item.SaveKey))
		{
			item.LoadState(allData[item.SaveKey].AsGodotDictionary());
		}
	}
	return true;
}
public override void _Process(double delta)
{
	if (saveables.Count == 0) return;

	autosaveTimer += delta;
	if (autosaveTimer >= AutosaveInterval)
	{
		autosaveTimer = 0.0;
		Save(0);
		GD.Print("[SaveManager] Automātiskā saglabāšana (autosave) pabeigta 0. vietā.");
	}
}
}
