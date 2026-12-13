using Godot;
using Godot.Collections;

public partial class FileDemo : Node
{
	public override void _Ready()
	{
		

		SaveManager saveManager = GetNode<SaveManager>("SaveManager");

saveManager.SaveSlotData(1, new Dictionary { ["player"] = "Anna", ["level"] = 4 });
saveManager.SaveSlotData(2, new Dictionary { ["player"] = "Jānis", ["level"] = 9 });

GD.Print($"[FileDemo] Slot 1 eksistē: {saveManager.SlotExists(1)}, Slot 2 eksistē: {saveManager.SlotExists(2)}, Slot 3 eksistē: {saveManager.SlotExists(3)}");
GD.Print("[FileDemo] Slot 1 saturs: ", saveManager.LoadSlotData(1));
GD.Print("[FileDemo] Slot 2 saturs: ", saveManager.LoadSlotData(2));

PlayerProfile profile = GetNode<PlayerProfile>("PlayerProfile");
saveManager.RegisterSaveable(profile);

profile.PlayerName = "Anna";
profile.BestLevel = 5;
profile.TotalXp = 320;
saveManager.Save(1);

profile.PlayerName = "Jānis";
profile.BestLevel = 9;
profile.TotalXp = 850;
saveManager.Save(2);

saveManager.Load(1);
GD.Print($"[FileDemo] Pēc Slot 1 ielādes: {profile.PlayerName}, BestLevel={profile.BestLevel}, TotalXp={profile.TotalXp}");
	}
}
