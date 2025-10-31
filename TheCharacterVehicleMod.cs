// Decompiled with JetBrains decompiler
// Type: TheCharacterVehicleMod
// Assembly: TheCharacterVehicleMod, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1CB642B1-5C5B-4813-8F34-BA6287D5C571
// Assembly location: C:\Users\clope\OneDrive\Desktop\TheCharacterVehicleModV1.2\TheCharacterVehicleMod.dll

using GTA;
using GTA.Math;
using GTA.Native;
using MadMilkman.Ini;
using NativeUI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class TheCharacterVehicleMod : Script
{
    private bool modActive;
    private bool autoEnableMod;
    private string openMenuKey = "F6";
    private string openMenuController1 = "ScriptPadRight";
    private string openMenuController2 = "ScriptLB";
    private UIMenu mainMenu;
    private UIMenu trunkMenu;
    private UIMenu trunkWeaponMenu;
    private MenuPool menuPool;
    private Vehicle selectedVehicleTrunk;
    private Vehicle mSaveCar;
    private Vehicle fSaveCar;
    private Vehicle tSaveCar;
    private UIMenuCheckboxItem activateItem;
    private UIMenuItem saveCarItem;
    private UIMenuItem clearSaveCarItem;
    private UIMenuItem spawnSaveCarItem;
    private UIMenuItem saveWeaponsItem;
    private UIMenuItem storeAllItem;
    private UIMenuItem storeEquippedItem;
    private UIMenuItem takeAllItem;
    private UIMenuItem noneItem;
    private IniFile file;
    private const string MAIN_PATH = ".\\scripts\\TheCharacterVehicleMod.ini";

    private Ped PlayerPed => Game.Player.Character;

    private Vehicle PlayerCurVehicle => this.PlayerPed.CurrentVehicle;

    private Vehicle CurrentSaveVehicle
    {
        get
        {
            Vehicle currentSaveVehicle = (Vehicle)null;
            if (this.Michael())
                currentSaveVehicle = this.mSaveCar;
            else if (this.Franklin())
                currentSaveVehicle = this.fSaveCar;
            else if (this.Trevor())
                currentSaveVehicle = this.tSaveCar;
            return currentSaveVehicle;
        }
    }

    private bool IsPlayerSwitching => Function.Call<bool>(Hash._0xD9D2CFFF49FAB35F);

    private bool IsInMission => Function.Call<bool>(Hash._0xA33CDCCDA663159E);

    public TheCharacterVehicleMod()
    {
        this.Tick += new EventHandler(this.OnTick);
        this.Tick += new EventHandler(this.ControllerSupport);
        this.KeyUp += new KeyEventHandler(this.OnKeyUp);
        this.ReadSettings();
        
            this.modActive = true;
        this.menuPool = new MenuPool();
        this.mainMenu = new UIMenu("", "THE CHARACTER VEHICLE MOD");
        this.activateItem = new UIMenuCheckboxItem("Activate Mod", this.modActive, "Activate this mod. There is also a hotkey to do so.");
        this.saveCarItem = new UIMenuItem("Save Current Vehicle", "Do you want to save the current car?\n\n~r~**WARNING**~w~\nSome vehicles may not be compatable with story missions. We're leaving it to your discretion.");
        this.clearSaveCarItem = new UIMenuItem("Clear Current Save Vehicle", "Do you want to clear this characters save car?");
        this.spawnSaveCarItem = new UIMenuItem("Spawn Saved Vehicle", "If the save car is not on the map, it will spawn at an available position on the street.");
        this.noneItem = new UIMenuItem("None");
        this.noneItem.Enabled = false;
        this.menuPool.Add(this.mainMenu);
        this.mainMenu.OnCheckboxChange += new CheckboxChangeEvent(this.OnCheckboxChange);
        this.mainMenu.OnItemSelect += new ItemSelectEvent(this.MainMenu_OnItemSelect);
        this.mainMenu.AddItem((UIMenuItem)this.activateItem);
        this.mainMenu.AddItem(this.saveCarItem);
        this.mainMenu.AddItem(this.clearSaveCarItem);
        this.mainMenu.AddItem(this.spawnSaveCarItem);
        this.menuPool.RefreshIndex();
        this.Interval = 0;
    }

    private void ControllerSupport(object sender, EventArgs e)
    {
        if (Game.CurrentInputMode != InputMode.GamePad || this.mainMenu.Visible || !Game.IsControlPressed(2, (GTA.Control)Enum.Parse(typeof(GTA.Control), this.openMenuController1)))
            return;
        Game.DisableControlThisFrame(2, GTA.Control.VehicleAim);
        if (Game.IsControlPressed(2, (GTA.Control)Enum.Parse(typeof(GTA.Control), this.openMenuController2)))
            this.mainMenu.Visible = true;
    }

    private void OnKeyUp(object sender, KeyEventArgs e)
    {
        try
        {
            if (this.menuPool == null)
                return;
            if (!this.InLosSantosCustoms() && !this.IsPlayerSwitching)
            {
                if (e.KeyCode == (Keys)Enum.Parse(typeof(Keys), this.openMenuKey) && !this.menuPool.IsAnyMenuOpen())
                    this.mainMenu.Visible = !this.mainMenu.Visible;
            }
            else if (this.mainMenu.Visible)
                this.mainMenu.Visible = false;
       //     if (e.KeyCode != (Keys)Enum.Parse(typeof(Keys), this.modActiveKey) || this.mainMenu.Visible || this.activateItem == null)
         //       return;
           // this.activateItem.Checked = !this.activateItem.Checked;
          //  this.modActive = this.activateItem.Checked;
           // this.NotifyModState();
        }
        catch (Exception ex)
        {
            UI.Notify("A keycode could not be read properly. Check TheCharacterVehicleMod.ini");
            UI.Notify(ex.Message);
        }
    }
    private void OnCheckboxChange(UIMenu sender, UIMenuCheckboxItem checkboxItem, bool Checked)
    {
        if (checkboxItem != this.activateItem)
            return;
        this.modActive = Checked;
        this.NotifyModState();
        this.SaveSettings();
    }

    private void MainMenu_OnItemSelect(UIMenu sender, UIMenuItem selectedItem, int index)
    {
        if (selectedItem == this.saveCarItem)
        {
            try
            {
                if (this.modActive)
                {
                    if ((Entity)this.PlayerCurVehicle != (Entity)null)
                    {
                        if (!this.IsMissionVehicle(this.PlayerCurVehicle) || this.IsSaveVehicle(this.PlayerCurVehicle))
                        {
                            if (!this.IsStoryVehicle(this.PlayerCurVehicle))
                            {
                                if (this.Michael())
                                {
                                    this.ForgetVehicle(this.mSaveCar);
                                    this.mSaveCar = this.PlayerCurVehicle;
                                    this.MarkAsMissionVehicle(this.mSaveCar, false);
                                    this.WriteToINI("M");
                                    UI.Notify("~b~Vehicle~w~ saved.");
                                }
                                else if (this.Franklin())
                                {
                                    this.ForgetVehicle(this.fSaveCar);
                                    this.fSaveCar = this.PlayerCurVehicle;
                                    this.MarkAsMissionVehicle(this.fSaveCar, false);
                                    this.WriteToINI("F");
                                    UI.Notify("~g~Vehicle~w~ saved.");
                                }
                                else if (this.Trevor())
                                {
                                    this.ForgetVehicle(this.tSaveCar);
                                    this.tSaveCar = this.PlayerCurVehicle;
                                    this.MarkAsMissionVehicle(this.tSaveCar, false);
                                    this.WriteToINI("T");
                                    UI.Notify("~o~Vehicle~w~ saved.");
                                }
                                else
                                    UI.Notify("~r~Unknown player model!");
                            }
                            else
                                UI.Notify("~r~Cannot save story mode vehicle!");
                        }
                        else
                            UI.Notify("~r~Cannot save mission vehicle!");
                    }
                    else
                        UI.Notify("~r~Must be in a car to save!");
                }
                else
                    UI.Notify("~r~The mod is not enabled!");
            }
            catch (Exception ex)
            {
                UI.Notify(ex.Message);
            }
        }
        if (selectedItem == this.clearSaveCarItem)
        {
            if (this.Michael())
                this.ClearSaveInINI("Michael");
            else if (this.Franklin())
                this.ClearSaveInINI("Franklin");
            else if (this.Trevor())
                this.ClearSaveInINI("Trevor");
        }
        if (selectedItem != this.spawnSaveCarItem)
            return;
        if (this.modActive)
            this.TrySpawnVehicle();
        else
            UI.Notify("~r~The mod is not enabled!");
    }

   
    private void OnTick(object sender, EventArgs e)
    {
        if (Game.IsLoading || this.IsInMission)
        {
            if (!((Entity)this.CurrentSaveVehicle != (Entity)null) || !(this.CurrentSaveVehicle.CurrentBlip != (Blip)null) || !this.CurrentSaveVehicle.CurrentBlip.Exists())
                return;
            this.CurrentSaveVehicle.CurrentBlip.Remove();
        }
        else
        {
            if (this.menuPool != null)
            {
                this.menuPool.ProcessMenus();
                this.SetMenuTitle(this.mainMenu, "THE CHARACTER VEHICLE MOD");

                if (this.IsPlayerSwitching)
                {
                    if (this.mainMenu.Visible)
                        this.mainMenu.Visible = false;
                }
            }
            if (!this.modActive)
                return;
            this.RemeberUnsavedVeh();
            this.CheckVehicleHealth();
        
            if (this.Michael())
                this.VehicleTick("M", VehicleHash.Tailgater, 3, this.fSaveCar, this.tSaveCar);
            else if (this.Franklin())
                this.VehicleTick("F", VehicleHash.Buffalo2, 2, this.mSaveCar, this.tSaveCar);
            else if (this.Trevor())
                this.VehicleTick("T", VehicleHash.Bodhi2, 17, this.mSaveCar, this.fSaveCar);
        }
    }



   

    private void SetMenuTitle(UIMenu menu, string caption)
    {
        if (!menu.Visible)
            return;
        if (this.Michael())
        {
            menu.Subtitle.Caption = "~b~" + caption;
            Sprite spriteBanner = new Sprite("shopui_title_graphics_michael", "shopui_title_graphics_michael", new Point(0, 0), new Size(0, 0));
            menu.SetBannerType(spriteBanner);
        }
        else if (this.Franklin())
        {
            menu.Subtitle.Caption = "~g~" + caption;
            Sprite spriteBanner = new Sprite("shopui_title_graphics_franklin", "shopui_title_graphics_franklin", new Point(0, 0), new Size(0, 0));
            menu.SetBannerType(spriteBanner);
        }
        else
        {
            if (!this.Trevor())
                return;
            menu.Subtitle.Caption = "~o~" + caption;
            Sprite spriteBanner = new Sprite("shopui_title_graphics_trevor", "shopui_title_graphics_trevor", new Point(0, 0), new Size(0, 0));
            menu.SetBannerType(spriteBanner);
        }
    }

    private void CheckVehicleHealth()
    {
        if (this.Michael())
        {
            if (!((Entity)this.mSaveCar != (Entity)null) || this.mSaveCar.Health > 0 && this.mSaveCar.IsDriveable)
                return;
            this.ForgetVehicle(this.mSaveCar);
            this.mSaveCar = (Vehicle)null;
        }
        else if (this.Franklin())
        {
            if (!((Entity)this.fSaveCar != (Entity)null) || this.fSaveCar.Health > 0 && this.fSaveCar.IsDriveable)
                return;
            this.ForgetVehicle(this.fSaveCar);
            this.fSaveCar = (Vehicle)null;
        }
        else
        {
            if (!this.Trevor() || !((Entity)this.tSaveCar != (Entity)null) || this.tSaveCar.Health > 0 && this.tSaveCar.IsDriveable)
                return;
            this.ForgetVehicle(this.tSaveCar);
            this.tSaveCar = (Vehicle)null;
        }
    }

    private void TrySpawnVehicle()
    {
        if (!this.SaveFileExists())
            return;
        Vector3 position = this.PlayerPed.Position + -this.PlayerPed.ForwardVector * 5f;
        if (this.Michael())
        {
            if ((Entity)this.mSaveCar != (Entity)null && this.IsMissionVehicle(this.mSaveCar))
            {
                UI.Notify("~b~Michael's~w~ save car is on the map.");
            }
            else
            {
                if (!((Entity)this.mSaveCar == (Entity)null) && (!((Entity)this.mSaveCar != (Entity)null) || this.IsMissionVehicle(this.mSaveCar)))
                    return;
                this.SpawnForChar("M", position);
            }
        }
        else if (this.Franklin())
        {
            if ((Entity)this.fSaveCar != (Entity)null && this.IsMissionVehicle(this.fSaveCar))
            {
                UI.Notify("~g~Franklin's~w~ save car is on the map.");
            }
            else
            {
                if (!((Entity)this.fSaveCar == (Entity)null) && (!((Entity)this.fSaveCar != (Entity)null) || this.IsMissionVehicle(this.fSaveCar)))
                    return;
                this.SpawnForChar("F", position);
            }
        }
        else
        {
            if (!this.Trevor())
                return;
            if ((Entity)this.tSaveCar != (Entity)null && this.IsMissionVehicle(this.tSaveCar))
                UI.Notify("~o~Trevor's~w~ save car is on the map.");
            else if ((Entity)this.tSaveCar == (Entity)null || (Entity)this.tSaveCar != (Entity)null && !this.IsMissionVehicle(this.tSaveCar))
                this.SpawnForChar("T", position);
        }
    }

    private void SpawnForChar(string characterInitial, Vector3 position)
    {
        this.file = new IniFile();
        this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
        switch (characterInitial)
        {
            case "M":
                if (!this.file.Sections.Contains("Michael") || string.IsNullOrEmpty(this.file.Sections["Michael"].Keys["VehicleHash"].Value))
                {
                    UI.Notify("~b~Michael~w~ has no save car.");
                    return;
                }
                break;
            case "F":
                if (!this.file.Sections.Contains("Franklin") || string.IsNullOrEmpty(this.file.Sections["Franklin"].Keys["VehicleHash"].Value))
                {
                    UI.Notify("~g~Franklin~w~ has no save car.");
                    return;
                }
                break;
            case "T":
                if (!this.file.Sections.Contains("Trevor") || string.IsNullOrEmpty(this.file.Sections["Trevor"].Keys["VehicleHash"].Value))
                {
                    UI.Notify("~o~Trevor~w~ has no save car.");
                    return;
                }
                break;
        }
        Model model = new Model(VehicleHash.Adder);
        model.Request();
        while (!model.IsLoaded)
            Script.Wait(1000);
        if (World.GetNearbyVehicles(this.PlayerPed.Position, 25f).Length != 0)
        {
            foreach (Vehicle nearbyVehicle in World.GetNearbyVehicles(this.PlayerPed.Position, 25f))
            {
                if (!nearbyVehicle.EngineRunning && nearbyVehicle.PassengerCount == 0 && (double)nearbyVehicle.Speed == 0.0 && nearbyVehicle.ClassType != VehicleClass.Motorcycles && nearbyVehicle.ClassType != VehicleClass.Helicopters && nearbyVehicle.ClassType != VehicleClass.Industrial && nearbyVehicle.ClassType != VehicleClass.Military && nearbyVehicle.ClassType != VehicleClass.Planes && nearbyVehicle.ClassType != VehicleClass.Boats && nearbyVehicle.ClassType != VehicleClass.Trains && nearbyVehicle.ClassType != VehicleClass.Service)
                {
                    Vehicle replace = nearbyVehicle;
                    this.ReadINIAndConfigureVehicle(characterInitial, replace);
                }
                else
                {
                    Vehicle vehicle = World.CreateVehicle(model, position);
                    vehicle.Position = World.GetNextPositionOnStreet(position, true);
                    this.ReadINIAndConfigureVehicle(characterInitial, vehicle);
                    break;
                }
            }
        }
        else
        {
            Vehicle vehicle = World.CreateVehicle(model, position);
            vehicle.Position = World.GetNextPositionOnStreet(position, true);
            this.ReadINIAndConfigureVehicle(characterInitial, vehicle);
        }
    }

    private void NotifyModState()
    {
        if (this.modActive)
        {
            UI.Notify("~y~The Character Vehicle Mod~w~ is enabled!");
        }
        else
        {
            if (this.modActive)
                return;
            UI.Notify("~y~The Character Vehicle Mod~w~ is disabled!");
        }
    }

    private void RemeberUnsavedVeh()
    {
        try
        {
            if (this.Michael())
                this.RememberUnsavedVehForChar("Michael");
            else if (this.Franklin())
            {
                this.RememberUnsavedVehForChar("Franklin");
            }
            else
            {
                if (!this.Trevor())
                    return;
                this.RememberUnsavedVehForChar("Trevor");
            }
        }
        catch (Exception ex)
        {
            UI.Notify("An internal error has occured");
            UI.Notify(ex.Message);
            
        }
    }

    private void RememberUnsavedVehForChar(string charName)
    {
        if (!this.SaveFileExists())
            return;
        this.file = new IniFile();
        this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
        if (this.file == null)
            return;
        IniSection section = this.file.Sections[charName];
        if (section != null && section.Keys.Contains("VehicleHash") && !(section.Keys["VehicleHash"].Value == string.Empty) && World.GetAllVehicles().Length != 0)
        {
            foreach (Vehicle allVehicle in World.GetAllVehicles((Model)(VehicleHash)double.Parse(section.Keys["VehicleHash"].Value)))
            {
                if (allVehicle.Health <= 0 && allVehicle.IsDriveable)
                {
                    if (!(allVehicle.CurrentBlip != (Blip)null) || !allVehicle.CurrentBlip.Exists())
                        break;
                    allVehicle.CurrentBlip.Remove();
                    break;
                }
                if (this.IsStoryVehicle(allVehicle))
                {
                    this.RemoveVehicle(allVehicle);
                    while ((Entity)allVehicle != (Entity)null)
                        Script.Yield();
                }
                if (allVehicle.NumberPlate == section.Keys["PlateNumber"].Value && (Entity)this.CurrentSaveVehicle == (Entity)null)
                {
                    switch (charName)
                    {
                        case "Michael":
                            this.CreateVehicleBlip(allVehicle, 3);
                            this.mSaveCar = allVehicle;
                            break;
                        case "Franklin":
                            this.CreateVehicleBlip(allVehicle, 2);
                            this.fSaveCar = allVehicle;
                            break;
                        case "Trevor":
                            this.CreateVehicleBlip(allVehicle, 17);
                            this.tSaveCar = allVehicle;
                            break;
                    }
                   
                }
            }
        }
    }

    private void VehicleTick(
      string characterFirstInitial,
      VehicleHash vehicleHash,
      int blipColor,
      Vehicle firstPlayerCar,
      Vehicle secondPlayerCar)
    {
        if ((Entity)firstPlayerCar != (Entity)null && firstPlayerCar.CurrentBlip.Exists())
            firstPlayerCar.CurrentBlip.Remove();
        if ((Entity)secondPlayerCar != (Entity)null && secondPlayerCar.CurrentBlip.Exists())
            secondPlayerCar.CurrentBlip.Remove();
        this.ConfigVehicleBlip(this.CurrentSaveVehicle, blipColor);
        if (World.GetAllVehicles((Model)vehicleHash).Length == 0)
            return;
        foreach (Vehicle allVehicle in World.GetAllVehicles((Model)vehicleHash))
        {
            if ((Entity)this.CurrentSaveVehicle == (Entity)null)
                this.ReadINIAndConfigureVehicle(characterFirstInitial, allVehicle);
            else if ((Entity)allVehicle != (Entity)null)
                this.RemoveVehicle(allVehicle);
        }
    }

    private void ConfigVehicleBlip(Vehicle saveCar, int blipColor)
    {
        if ((Entity)saveCar == (Entity)null || !((Entity)this.CurrentSaveVehicle != (Entity)null))
            return;
        if ((Entity)this.PlayerCurVehicle == (Entity)saveCar)
        {
            if (saveCar.CurrentBlip.Exists())
                saveCar.CurrentBlip.Remove();
        }
        else if (!saveCar.CurrentBlip.Exists())
            this.CreateVehicleBlip(saveCar, blipColor);
    }

    private void ForgetVehicle(Vehicle v)
    {
        try
        {
            if (!((Entity)v != (Entity)null))
                return;
            if (v.CurrentBlip != (Blip)null && v.CurrentBlip.Exists())
                v.CurrentBlip.Remove();
            Function.Call(Hash._0xAD738C3085FE7E11, (InputArgument)v.Handle, (InputArgument)false, (InputArgument)false);
            v.MarkAsNoLongerNeeded();
        }
        catch (Exception ex)
        {
            UI.Notify("Could not unmark vehicle");
            UI.Notify(ex.Message);
        }
    }

    private void ReadSettings()
    {
        if (!this.SaveFileExists())
        {
            this.file = new IniFile();
            IniSection iniSection = this.file.Sections.Add("Settings");
            iniSection.Keys.Add("AutoEnableMod", this.autoEnableMod.ToString());
            //iniSection.Keys.Add("ModActiveKey", this.modActiveKey);
            iniSection.Keys.Add("OpenMenuKey", this.openMenuKey);
            iniSection.Keys.Add("OpenMenuController1", this.openMenuController1);
            iniSection.Keys.Add("OpenMenuController2", this.openMenuController2);
            this.file.Save(".\\scripts\\TheCharacterVehicleMod.ini");
        }
        else
        {
            try
            {
                this.file = new IniFile();
                this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
                IniSection section = this.file.Sections["Settings"];
                this.autoEnableMod = bool.Parse(section.Keys["AutoEnableMod"].Value);
                //this.modActiveKey = section.Keys["ModActiveKey"].Value;
                this.openMenuKey = section.Keys["OpenMenuKey"].Value;
                this.openMenuController1 = section.Keys["OpenMenuController1"].Value;
                this.openMenuController2 = section.Keys["OpenMenuController2"].Value;
            }
            catch (Exception ex)
            {
                UI.Notify("Please delete or fix TheCharacterVehicleMod.ini file.");
                UI.Notify(ex.Message);
            }
        }
    }

    private void SaveSettings()
    {
        if (!this.SaveFileExists())
            return;
        try
        {
            this.file = new IniFile();
            this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
            this.file.Sections["Settings"].Keys["AutoEnableMod"].Value = this.modActive.ToString();
            this.file.Save(".\\scripts\\TheCharacterVehicleMod.ini");
            UI.Notify("Settings saved.");
        }
        catch (Exception ex)
        {
            UI.Notify("Error has occured.");
            UI.Notify(ex.Message);
        }
    }

    private void TryWriteNewINI()
    {
        if (this.SaveFileExists())
            return;
        try
        {
            this.file = new IniFile();
            IniSection iniSection = this.file.Sections.Add("Settings");
            iniSection.Keys.Add("AutoEnableMod");
            iniSection.Keys["AutoEnableMod"].Value = this.autoEnableMod.ToString();
            //iniSection.Keys.Add("ModActiveKey");
            //iniSection.Keys["ModActiveKey"].Value = this.modActiveKey;
            iniSection.Keys.Add("OpenMenuKey");
            iniSection.Keys["OpenMenuKey"].Value = this.openMenuKey;
            iniSection.Keys.Add("OpenMenuController1");
            iniSection.Keys["OpenMenuController1"].TrailingComment.Text = "For all controls (xbox/ps4 controller) see README file.";
            iniSection.Keys["OpenMenuController1"].Value = this.openMenuController1;
            iniSection.Keys.Add("OpenMenuController2");
            iniSection.Keys["OpenMenuController2"].Value = this.openMenuController2;
            this.WriteNewSection("Michael");
            this.WriteNewSection("Franklin");
            this.WriteNewSection("Trevor");
            this.file.Save(".\\scripts\\TheCharacterVehicleMod.ini");
        }
        catch (Exception ex)
        {
            UI.Notify("TheCharacterVehicleMod.ini could not be written.");
            UI.Notify(ex.Message);
        }
    }

    private void WriteNewSection(string sectionName)
    {
        IniSection iniSection = this.file.Sections.Add(sectionName);
        iniSection.TrailingComment.Text = "Save settings for " + sectionName + ".";
        iniSection.Keys.Add("VehicleHash");
        iniSection.Keys.Add("VehicleHealth");
        iniSection.Keys.Add("PrimaryColor");
        iniSection.Keys.Add("SecondaryColor");
        iniSection.Keys.Add("Pearlescent");
        iniSection.Keys.Add("TrimColor");
        iniSection.Keys.Add("PlateNumber");
        iniSection.Keys.Add("Armour");
        iniSection.Keys.Add("Brakes");
        iniSection.Keys.Add("FrontBumper");
        iniSection.Keys.Add("RearBumper");
        iniSection.Keys.Add("Chasis");
        iniSection.Keys.Add("Engine");
        iniSection.Keys.Add("Fenders");
        iniSection.Keys.Add("Exhaust");
        iniSection.Keys.Add("Grille");
        iniSection.Keys.Add("Hood");
        iniSection.Keys.Add("Horn");
        iniSection.Keys.Add("Xenon");
        iniSection.Keys.Add("NeonColor");
        iniSection.Keys.Add("NeonBack");
        iniSection.Keys.Add("NeonFront");
        iniSection.Keys.Add("NeonLeft");
        iniSection.Keys.Add("NeonRight");
        iniSection.Keys.Add("Plate");
        iniSection.Keys.Add("Roof");
        iniSection.Keys.Add("Skirts");
        iniSection.Keys.Add("Spoiler");
        iniSection.Keys.Add("Suspension");
        iniSection.Keys.Add("Transmission");
        iniSection.Keys.Add("Turbo");
        iniSection.Keys.Add("WheelType");
        iniSection.Keys.Add("BackWheels");
        iniSection.Keys.Add("FrontWheelVariation");
        iniSection.Keys.Add("BackWheelVariation");
        iniSection.Keys.Add("FrontWheels");
        iniSection.Keys.Add("WheelColor");
        iniSection.Keys.Add("BulletProofTires");
        iniSection.Keys.Add("TireSmoke");
        iniSection.Keys.Add("TireSmokeColor");
        iniSection.Keys.Add("Windows");
        iniSection.Keys.Add("WindowTint");
        iniSection.Keys.Add("Livery");
    }

    private void WriteToINI(string characterFirstInitial)
    {
        this.TryWriteNewINI();
        this.file = new IniFile();
        this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
        switch (characterFirstInitial)
        {
            case "M":
                this.WriteSection(this.mSaveCar, "Michael");
                break;
            case "F":
                this.WriteSection(this.fSaveCar, "Franklin");
                break;
            case "T":
                this.WriteSection(this.tSaveCar, "Trevor");
                break;
        }
        this.file.Save(".\\scripts\\TheCharacterVehicleMod.ini");
    }

    private void WriteSection(Vehicle v, string sectionName)
    {
        if ((Entity)v == (Entity)null)
            return;
        IniSection iniSection = this.file.Sections[sectionName] ?? this.file.Sections.Add(sectionName);
        if (iniSection.Keys.Contains("VehicleHash"))
            iniSection.Keys["VehicleHash"].Value = v.Model.GetHashCode().ToString();
        else
            iniSection.Keys.Add("VehicleHash", v.Model.GetHashCode().ToString());
        int num;
        if (iniSection.Keys.Contains("VehicleHealth"))
        {
            IniKey key = iniSection.Keys["VehicleHealth"];
            num = v.Health;
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.Health;
            string str = num.ToString();
            keys.Add("VehicleHealth", str);
        }
        VehicleColor vehicleColor;
        if (iniSection.Keys.Contains("PrimaryColor"))
        {
            IniKey key = iniSection.Keys["PrimaryColor"];
            vehicleColor = v.PrimaryColor;
            string str = vehicleColor.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            vehicleColor = v.PrimaryColor;
            string str = vehicleColor.ToString();
            keys.Add("PrimaryColor", str);
        }
        if (iniSection.Keys.Contains("SecondaryColor"))
        {
            IniKey key = iniSection.Keys["SecondaryColor"];
            vehicleColor = v.SecondaryColor;
            string str = vehicleColor.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            vehicleColor = v.SecondaryColor;
            string str = vehicleColor.ToString();
            keys.Add("SecondaryColor", str);
        }
        if (iniSection.Keys.Contains("Pearlescent"))
        {
            IniKey key = iniSection.Keys["Pearlescent"];
            vehicleColor = v.PearlescentColor;
            string str = vehicleColor.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            vehicleColor = v.PearlescentColor;
            string str = vehicleColor.ToString();
            keys.Add("Pearlescent", str);
        }
        if (iniSection.Keys.Contains("TrimColor"))
        {
            IniKey key = iniSection.Keys["TrimColor"];
            vehicleColor = v.TrimColor;
            string str = vehicleColor.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            vehicleColor = v.TrimColor;
            string str = vehicleColor.ToString();
            keys.Add("TrimColor", str);
        }
        if (iniSection.Keys.Contains("PlateNumber"))
            iniSection.Keys["PlateNumber"].Value = v.NumberPlate;
        else
            iniSection.Keys.Add("PlateNumber", v.NumberPlate);
        if (iniSection.Keys.Contains("Armour"))
        {
            IniKey key = iniSection.Keys["Armour"];
            num = v.GetMod(VehicleMod.Armor);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Armor);
            string str = num.ToString();
            keys.Add("Armour", str);
        }
        if (iniSection.Keys.Contains("Brakes"))
        {
            IniKey key = iniSection.Keys["Brakes"];
            num = v.GetMod(VehicleMod.Brakes);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Brakes);
            string str = num.ToString();
            keys.Add("Brakes", str);
        }
        if (iniSection.Keys.Contains("FrontBumper"))
        {
            IniKey key = iniSection.Keys["FrontBumper"];
            num = v.GetMod(VehicleMod.FrontBumper);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.FrontBumper);
            string str = num.ToString();
            keys.Add("FrontBumper", str);
        }
        if (iniSection.Keys.Contains("RearBumper"))
        {
            IniKey key = iniSection.Keys["RearBumper"];
            num = v.GetMod(VehicleMod.RearBumper);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.RearBumper);
            string str = num.ToString();
            keys.Add("RearBumper", str);
        }
        if (iniSection.Keys.Contains("Chasis"))
        {
            IniKey key = iniSection.Keys["Chasis"];
            num = v.GetMod(VehicleMod.Frame);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Frame);
            string str = num.ToString();
            keys.Add("Chasis", str);
        }
        if (iniSection.Keys.Contains("Engine"))
        {
            IniKey key = iniSection.Keys["Engine"];
            num = v.GetMod(VehicleMod.Engine);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Engine);
            string str = num.ToString();
            keys.Add("Engine", str);
        }
        if (iniSection.Keys.Contains("Fenders"))
        {
            IniKey key = iniSection.Keys["Fenders"];
            num = v.GetMod(VehicleMod.Fender);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Fender);
            string str = num.ToString();
            keys.Add("Fenders", str);
        }
        if (iniSection.Keys.Contains("Exhaust"))
        {
            IniKey key = iniSection.Keys["Exhaust"];
            num = v.GetMod(VehicleMod.Exhaust);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Exhaust);
            string str = num.ToString();
            keys.Add("Exhaust", str);
        }
        if (iniSection.Keys.Contains("Grille"))
        {
            IniKey key = iniSection.Keys["Grille"];
            num = v.GetMod(VehicleMod.Grille);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Grille);
            string str = num.ToString();
            keys.Add("Grille", str);
        }
        if (iniSection.Keys.Contains("Hood"))
        {
            IniKey key = iniSection.Keys["Hood"];
            num = v.GetMod(VehicleMod.Hood);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Hood);
            string str = num.ToString();
            keys.Add("Hood", str);
        }
        if (iniSection.Keys.Contains("Horn"))
        {
            IniKey key = iniSection.Keys["Horn"];
            num = v.GetMod(VehicleMod.Horns);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Horns);
            string str = num.ToString();
            keys.Add("Horn", str);
        }
        bool flag;
        if (iniSection.Keys.Contains("Xenon"))
        {
            IniKey key = iniSection.Keys["Xenon"];
            flag = v.IsToggleModOn(VehicleToggleMod.XenonHeadlights);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsToggleModOn(VehicleToggleMod.XenonHeadlights);
            string str = flag.ToString();
            keys.Add("Xenon", str);
        }
        Color color;
        if (iniSection.Keys.Contains("NeonColor"))
        {
            IniKey key = iniSection.Keys["NeonColor"];
            color = v.NeonLightsColor;
            num = color.ToArgb();
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            color = v.NeonLightsColor;
            num = color.ToArgb();
            string str = num.ToString();
            keys.Add("NeonColor", str);
        }
        if (iniSection.Keys.Contains("NeonBack"))
        {
            IniKey key = iniSection.Keys["NeonBack"];
            flag = v.IsNeonLightsOn(VehicleNeonLight.Back);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsNeonLightsOn(VehicleNeonLight.Back);
            string str = flag.ToString();
            keys.Add("NeonBack", str);
        }
        if (iniSection.Keys.Contains("NeonFront"))
        {
            IniKey key = iniSection.Keys["NeonFront"];
            flag = v.IsNeonLightsOn(VehicleNeonLight.Front);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsNeonLightsOn(VehicleNeonLight.Front);
            string str = flag.ToString();
            keys.Add("NeonFront", str);
        }
        if (iniSection.Keys.Contains("NeonLeft"))
        {
            IniKey key = iniSection.Keys["NeonLeft"];
            flag = v.IsNeonLightsOn(VehicleNeonLight.Left);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsNeonLightsOn(VehicleNeonLight.Left);
            string str = flag.ToString();
            keys.Add("NeonLeft", str);
        }
        if (iniSection.Keys.Contains("NeonRight"))
        {
            IniKey key = iniSection.Keys["NeonRight"];
            flag = v.IsNeonLightsOn(VehicleNeonLight.Right);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsNeonLightsOn(VehicleNeonLight.Right);
            string str = flag.ToString();
            keys.Add("NeonRight", str);
        }
        if (iniSection.Keys.Contains("Plate"))
        {
            IniKey key = iniSection.Keys["Plate"];
            num = v.GetMod(VehicleMod.PlateHolder);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.PlateHolder);
            string str = num.ToString();
            keys.Add("Plate", str);
        }
        if (iniSection.Keys.Contains("Roof"))
        {
            IniKey key = iniSection.Keys["Roof"];
            num = v.GetMod(VehicleMod.Roof);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Roof);
            string str = num.ToString();
            keys.Add("Roof", str);
        }
        if (iniSection.Keys.Contains("Skirts"))
        {
            IniKey key = iniSection.Keys["Skirts"];
            num = v.GetMod(VehicleMod.SideSkirt);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.SideSkirt);
            string str = num.ToString();
            keys.Add("Skirts", str);
        }
        if (iniSection.Keys.Contains("Spoiler"))
        {
            IniKey key = iniSection.Keys["Spoiler"];
            num = v.GetMod(VehicleMod.Spoilers);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Spoilers);
            string str = num.ToString();
            keys.Add("Spoiler", str);
        }
        if (iniSection.Keys.Contains("Suspension"))
        {
            IniKey key = iniSection.Keys["Suspension"];
            num = v.GetMod(VehicleMod.Suspension);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Suspension);
            string str = num.ToString();
            keys.Add("Suspension", str);
        }
        if (iniSection.Keys.Contains("Transmission"))
        {
            IniKey key = iniSection.Keys["Transmission"];
            num = v.GetMod(VehicleMod.Transmission);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Transmission);
            string str = num.ToString();
            keys.Add("Transmission", str);
        }
        if (iniSection.Keys.Contains("Turbo"))
        {
            IniKey key = iniSection.Keys["Turbo"];
            flag = v.IsToggleModOn(VehicleToggleMod.Turbo);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsToggleModOn(VehicleToggleMod.Turbo);
            string str = flag.ToString();
            keys.Add("Turbo", str);
        }
        if (iniSection.Keys.Contains("WheelType"))
            iniSection.Keys["WheelType"].Value = v.WheelType.ToString();
        else
            iniSection.Keys.Add("WheelType", v.WheelType.ToString());
        if (iniSection.Keys.Contains("BackWheels"))
        {
            IniKey key = iniSection.Keys["BackWheels"];
            num = v.GetMod(VehicleMod.BackWheels);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.BackWheels);
            string str = num.ToString();
            keys.Add("BackWheels", str);
        }
        if (iniSection.Keys.Contains("FrontWheels"))
        {
            IniKey key = iniSection.Keys["FrontWheels"];
            num = v.GetMod(VehicleMod.FrontWheels);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.FrontWheels);
            string str = num.ToString();
            keys.Add("FrontWheels", str);
        }
        if (iniSection.Keys.Contains("FrontWheelVariation"))
        {
            IniKey key = iniSection.Keys["FrontWheelVariation"];
            flag = Function.Call<bool>(Hash._0xB3924ECD70E095DC, (InputArgument)v, (InputArgument)23);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = Function.Call<bool>(Hash._0xB3924ECD70E095DC, (InputArgument)v, (InputArgument)23);
            string str = flag.ToString();
            keys.Add("FrontWheelVariation", str);
        }
        if (iniSection.Keys.Contains("BackWheelVariation"))
        {
            IniKey key = iniSection.Keys["BackWheelVariation"];
            flag = Function.Call<bool>(Hash._0xB3924ECD70E095DC, (InputArgument)v, (InputArgument)24);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = Function.Call<bool>(Hash._0xB3924ECD70E095DC, (InputArgument)v, (InputArgument)24);
            string str = flag.ToString();
            keys.Add("BackWheelVariation", str);
        }
        if (iniSection.Keys.Contains("WheelColor"))
        {
            IniKey key = iniSection.Keys["WheelColor"];
            vehicleColor = v.RimColor;
            string str = vehicleColor.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            vehicleColor = v.RimColor;
            string str = vehicleColor.ToString();
            keys.Add("WheelColor", str);
        }
        if (iniSection.Keys.Contains("BulletProofTires"))
        {
            IniKey key = iniSection.Keys["BulletProofTires"];
            flag = v.CanTiresBurst;
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.CanTiresBurst;
            string str = flag.ToString();
            keys.Add("BulletProofTires", str);
        }
        if (iniSection.Keys.Contains("TireSmoke"))
        {
            IniKey key = iniSection.Keys["TireSmoke"];
            flag = v.IsToggleModOn(VehicleToggleMod.TireSmoke);
            string str = flag.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            flag = v.IsToggleModOn(VehicleToggleMod.TireSmoke);
            string str = flag.ToString();
            keys.Add("TireSmoke", str);
        }
        if (iniSection.Keys.Contains("TireSmokeColor"))
        {
            IniKey key = iniSection.Keys["TireSmokeColor"];
            color = v.TireSmokeColor;
            num = color.ToArgb();
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            color = v.TireSmokeColor;
            num = color.ToArgb();
            string str = num.ToString();
            keys.Add("TireSmokeColor", str);
        }
        if (iniSection.Keys.Contains("Windows"))
        {
            IniKey key = iniSection.Keys["Windows"];
            num = v.GetMod(VehicleMod.Windows);
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.GetMod(VehicleMod.Windows);
            string str = num.ToString();
            keys.Add("Windows", str);
        }
        if (iniSection.Keys.Contains("WindowTint"))
            iniSection.Keys["WindowTint"].Value = v.WindowTint.ToString();
        else
            iniSection.Keys.Add("WindowTint", v.WindowTint.ToString());
        if (iniSection.Keys.Contains("Livery"))
        {
            IniKey key = iniSection.Keys["Livery"];
            num = v.Livery;
            string str = num.ToString();
            key.Value = str;
        }
        else
        {
            IniKeyCollection keys = iniSection.Keys;
            num = v.Livery;
            string str = num.ToString();
            keys.Add("Livery", str);
        }
    }

    private void ReadINIAndConfigureVehicle(string characterFirstInitial, Vehicle replace)
    {
        if (!this.SaveFileExists())
            return;
        try
        {
            switch (characterFirstInitial)
            {
                case "M":
                    this.ConfigureNewVehicle("Michael", replace, this.mSaveCar);
                    break;
                case "F":
                    this.ConfigureNewVehicle("Franklin", replace, this.fSaveCar);
                    break;
                case "T":
                    this.ConfigureNewVehicle("Trevor", replace, this.tSaveCar);
                    break;
            }
        }
        catch (Exception ex)
        {
            UI.Notify("TheCharacterVehicleMod.ini could not be read. Did not create vehicle.");
            UI.Notify(ex.Message);
        }
    }

    private void ConfigureNewVehicle(string sectionName, Vehicle originalVehicle, Vehicle newVehicle)
    {
        if ((Entity)this.CurrentSaveVehicle != (Entity)null)
            return;
        bool flag = false;
        Vector3 position = originalVehicle.Position;
        Vector3 rotation = originalVehicle.Rotation;
        this.file = new IniFile();
        this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
        IniSection section = this.file.Sections[sectionName];
        if (section == null || !section.Keys.Contains("VehicleHash") || string.IsNullOrEmpty(section.Keys["VehicleHash"].Value))
            return;
        if ((Entity)this.PlayerPed.CurrentVehicle == (Entity)originalVehicle)
            flag = true;
        this.RemoveVehicle(originalVehicle);
        VehicleHash hash = (VehicleHash)double.Parse(section.Keys["VehicleHash"].Value);
        Model model = new Model(hash);
        model.Request();
        while (!model.IsLoaded)
            Script.Yield();
        newVehicle = World.CreateVehicle((Model)hash, position);
        switch (sectionName)
        {
            case "Michael":
                this.mSaveCar = newVehicle;
                break;
            case "Franklin":
                this.fSaveCar = newVehicle;
                break;
            case "Trevor":
                this.tSaveCar = newVehicle;
                break;
        }
        newVehicle.Rotation = rotation;
        newVehicle.Health = int.Parse(section.Keys["VehicleHealth"].Value);
        newVehicle.PrimaryColor = (VehicleColor)Enum.Parse(typeof(VehicleColor), section.Keys["PrimaryColor"].Value);
        newVehicle.SecondaryColor = (VehicleColor)Enum.Parse(typeof(VehicleColor), section.Keys["SecondaryColor"].Value);
        newVehicle.PearlescentColor = (VehicleColor)Enum.Parse(typeof(VehicleColor), section.Keys["Pearlescent"].Value);
        newVehicle.TrimColor = (VehicleColor)Enum.Parse(typeof(VehicleColor), section.Keys["TrimColor"].Value);
        newVehicle.NumberPlate = section.Keys["PlateNumber"].Value;
        newVehicle.InstallModKit();
        newVehicle.SetMod(VehicleMod.Armor, int.Parse(section.Keys["Armour"].Value), false);
        newVehicle.SetMod(VehicleMod.Brakes, int.Parse(section.Keys["Brakes"].Value), false);
        newVehicle.SetMod(VehicleMod.FrontBumper, int.Parse(section.Keys["FrontBumper"].Value), false);
        newVehicle.SetMod(VehicleMod.RearBumper, int.Parse(section.Keys["RearBumper"].Value), false);
        newVehicle.SetMod(VehicleMod.Frame, int.Parse(section.Keys["Chasis"].Value), false);
        newVehicle.SetMod(VehicleMod.Engine, int.Parse(section.Keys["Engine"].Value), false);
        newVehicle.SetMod(VehicleMod.Fender, int.Parse(section.Keys["Fenders"].Value), false);
        newVehicle.SetMod(VehicleMod.Exhaust, int.Parse(section.Keys["Exhaust"].Value), false);
        newVehicle.SetMod(VehicleMod.Grille, int.Parse(section.Keys["Grille"].Value), false);
        newVehicle.SetMod(VehicleMod.Hood, int.Parse(section.Keys["Hood"].Value), false);
        newVehicle.SetMod(VehicleMod.Horns, int.Parse(section.Keys["Horn"].Value), false);
        newVehicle.ToggleMod(VehicleToggleMod.XenonHeadlights, bool.Parse(section.Keys["Xenon"].Value));
        newVehicle.SetNeonLightsOn(VehicleNeonLight.Back, bool.Parse(section.Keys["NeonBack"].Value));
        newVehicle.SetNeonLightsOn(VehicleNeonLight.Front, bool.Parse(section.Keys["NeonFront"].Value));
        newVehicle.SetNeonLightsOn(VehicleNeonLight.Left, bool.Parse(section.Keys["NeonLeft"].Value));
        newVehicle.SetNeonLightsOn(VehicleNeonLight.Right, bool.Parse(section.Keys["NeonRight"].Value));
        newVehicle.NeonLightsColor = Color.FromArgb(int.Parse(section.Keys["NeonColor"].Value));
        newVehicle.SetMod(VehicleMod.PlateHolder, int.Parse(section.Keys["Plate"].Value), false);
        newVehicle.SetMod(VehicleMod.Roof, int.Parse(section.Keys["Roof"].Value), false);
        newVehicle.SetMod(VehicleMod.SideSkirt, int.Parse(section.Keys["Skirts"].Value), false);
        newVehicle.SetMod(VehicleMod.Spoilers, int.Parse(section.Keys["Spoiler"].Value), false);
        newVehicle.SetMod(VehicleMod.Suspension, int.Parse(section.Keys["Suspension"].Value), false);
        newVehicle.SetMod(VehicleMod.Transmission, int.Parse(section.Keys["Transmission"].Value), false);
        newVehicle.ToggleMod(VehicleToggleMod.Turbo, bool.Parse(section.Keys["Turbo"].Value));
        newVehicle.WheelType = (VehicleWheelType)Enum.Parse(typeof(VehicleWheelType), section.Keys["WheelType"].Value);
        newVehicle.SetMod(VehicleMod.FrontWheels, int.Parse(section.Keys["FrontWheels"].Value), bool.Parse(section.Keys["FrontWheelVariation"].Value));
        newVehicle.SetMod(VehicleMod.BackWheels, int.Parse(section.Keys["BackWheels"].Value), bool.Parse(section.Keys["BackWheelVariation"].Value));
        newVehicle.RimColor = (VehicleColor)Enum.Parse(typeof(VehicleColor), section.Keys["WheelColor"].Value);
        newVehicle.CanTiresBurst = bool.Parse(section.Keys["BulletProofTires"].Value);
        newVehicle.ToggleMod(VehicleToggleMod.TireSmoke, bool.Parse(section.Keys["TireSmoke"].Value));
        newVehicle.TireSmokeColor = Color.FromArgb(int.Parse(section.Keys["TireSmokeColor"].Value));
        newVehicle.SetMod(VehicleMod.Windows, int.Parse(section.Keys["Windows"].Value), false);
        newVehicle.WindowTint = (VehicleWindowTint)Enum.Parse(typeof(VehicleWindowTint), section.Keys["WindowTint"].Value);
        newVehicle.Livery = int.Parse(section.Keys["Livery"].Value);
        this.MarkAsMissionVehicle(newVehicle, false);
        if (flag)
            this.PlayerPed.SetIntoVehicle(newVehicle, VehicleSeat.Driver);
        
    }


   


   
    private unsafe void RemoveVehicle(Vehicle v)
    {
        v.MarkAsNoLongerNeeded();
        int handle = v.Handle;
        Function.Call(Hash._0xAD738C3085FE7E11, (InputArgument)handle, (InputArgument)false, (InputArgument)true);
        Function.Call(Hash._0xEA386986E786A54F, &handle);
    }

    private void CreateVehicleBlip(Vehicle vehicle, int blipColor)
    {
        if (vehicle.CurrentBlip != (Blip)null && vehicle.CurrentBlip.Exists() || vehicle.Health <= 0 || !vehicle.IsDriveable)
            return;
        Blip blip = vehicle.AddBlip();
        blip.Sprite = BlipSprite.PersonalVehicleCar;
        Function.Call(Hash._0x03D7FB09E75D6B7E, (InputArgument)blip, (InputArgument)blipColor);
        blip.Name = "Personal Vehicle";
    }

    private int GetHashKey(string value)
    {
        return Function.Call<int>(Hash._0xD24D37CC275948CC, (InputArgument)value);
    }

    private int PlayerHash() => this.PlayerPed.Model.Hash;

    private bool InLosSantosCustoms()
    {
        int num;
        if (Function.Call<int>(Hash._0xB0F7F8663821D9C3, (InputArgument)this.PlayerPed.Position.X, (InputArgument)this.PlayerPed.Position.Y, (InputArgument)this.PlayerPed.Position.Z) != 39938)
        {
            if (Function.Call<int>(Hash._0xB0F7F8663821D9C3, (InputArgument)this.PlayerPed.Position.X, (InputArgument)this.PlayerPed.Position.Y, (InputArgument)this.PlayerPed.Position.Z) != 93442)
            {
                if (Function.Call<int>(Hash._0xB0F7F8663821D9C3, (InputArgument)this.PlayerPed.Position.X, (InputArgument)this.PlayerPed.Position.Y, (InputArgument)this.PlayerPed.Position.Z) != 37890)
                {
                    if (Function.Call<int>(Hash._0xB0F7F8663821D9C3, (InputArgument)this.PlayerPed.Position.X, (InputArgument)this.PlayerPed.Position.Y, (InputArgument)this.PlayerPed.Position.Z) != 9474)
                    {
                        num = Function.Call<int>(Hash._0xB0F7F8663821D9C3, (InputArgument)this.PlayerPed.Position.X, (InputArgument)this.PlayerPed.Position.Y, (InputArgument)this.PlayerPed.Position.Z) == 115714 ? 1 : 0;
                        goto label_6;
                    }
                }
            }
        }
        num = 1;
    label_6:
        return num != 0;
    }

    private bool IsMissionVehicle(Vehicle v)
    {
        return Function.Call<bool>(Hash._0x0A7B270912999B3C, (InputArgument)(Entity)v);
    }

    private void MarkAsMissionVehicle(Vehicle v, bool byThisScript)
    {
        Function.Call(Hash._0xAD738C3085FE7E11, (InputArgument)v.Handle, (InputArgument)true, (InputArgument)byThisScript);
    }

    private bool IsSaveVehicle(Vehicle v)
    {
        return (Entity)v == (Entity)this.mSaveCar || (Entity)v == (Entity)this.tSaveCar || (Entity)v == (Entity)this.fSaveCar;
    }

    private void ClearSaveInINI(string charName)
    {
        try
        {
            if (!this.SaveFileExists())
                return;
            this.file = new IniFile();
            this.file.Load(".\\scripts\\TheCharacterVehicleMod.ini");
            IniSection section = this.file.Sections[charName];
            if (section != null)
            {
                foreach (IniKey key in (IniItemCollection<IniKey>)section.Keys)
                    key.Value = "";
                if ((Entity)this.CurrentSaveVehicle != (Entity)null)
                    this.ForgetVehicle(this.CurrentSaveVehicle);
                this.file.Save(".\\scripts\\TheCharacterVehicleMod.ini");
                switch (charName)
                {
                    case "Michael":
                        UI.Notify("~b~Save~w~ cleared!");
                        break;
                    case "Franklin":
                        UI.Notify("~g~Save~w~ cleared!");
                        break;
                    case "Trevor":
                        UI.Notify("~o~Save~w~ cleared!");
                        break;
                }
            }
            else
            {
                switch (charName)
                {
                    case "Michael":
                        UI.Notify("No ~b~save~w~ found!");
                        break;
                    case "Franklin":
                        UI.Notify("No ~g~save~w~ found!");
                        break;
                    case "Trevor":
                        UI.Notify("No ~o~save~w~ found!");
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            UI.Notify("An error has occured.");
            UI.Notify(ex.Message);
        }
    }

    private bool Michael() => this.PlayerHash() == this.GetHashKey("PLAYER_ZERO");

    private bool Franklin() => this.PlayerHash() == this.GetHashKey("PLAYER_ONE");

    private bool Trevor() => this.PlayerHash() == this.GetHashKey("PLAYER_TWO");

    private bool SaveFileExists()
    {
        return File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\TheCharacterVehicleMod.ini");
    }

    private Blip[] GetActiveBlips()
    {
        List<Blip> blipList = new List<Blip>();
        IEnumerator enumerator = Enum.GetValues(typeof(BlipSprite)).GetEnumerator();
        try
        {
        label_5:
            while (enumerator.MoveNext())
            {
                BlipSprite current = (BlipSprite)enumerator.Current;
                int handle = Function.Call<int>(Hash._0x1BEDE233E6CD2A1F, (InputArgument)(int)current);
                while (true)
                {
                    if (Function.Call<bool>(Hash._0xA6DB27D19ECBB7DA, (InputArgument)handle))
                    {
                        blipList.Add(new Blip(handle));
                        handle = Function.Call<int>(Hash._0x14F96AA50D6FBEA7, (InputArgument)(int)current);
                    }
                    else
                        goto label_5;
                }
            }
        }
        finally
        {
            if (enumerator is IDisposable disposable)
                disposable.Dispose();
        }
        return blipList.ToArray();
    }

    private void DisableMoveControls()
    {
        foreach (GTA.Control control in new List<GTA.Control>()
    {
      GTA.Control.MoveDown,
      GTA.Control.MoveUp,
      GTA.Control.MoveRight,
      GTA.Control.MoveLeft
    })
            Game.DisableControlThisFrame(2, control);
    }

    private Vector3 TrunkPosition(Vehicle vehicle)
    {
        Vector3 vector3 = new Vector3();
        int num = Function.Call<int>(Hash._0xFB71170B7E76ACBA, (InputArgument)vehicle.Handle, (InputArgument)"boot");
        return Function.Call<Vector3>(Hash._0x44A8FCB8ED227738, (InputArgument)vehicle.Handle, (InputArgument)num);
    }

    





    private bool IsStoryVehicle(Vehicle v)
    {
        bool flag = false;
        if (v.Model.Hash == -1008861746 || v.Model.Hash == 736902334 || v.Model.Hash == -1435919434)
            flag = true;
        return flag;
    }

    private float RequiredDistance(Vehicle v)
    {
        float num = 0.0f;
        if ((double)Vector3.Angle(this.PlayerPed.Position - v.Position, -v.ForwardVector) <= 50.0)
            num = v.ClassType != VehicleClass.SUVs ? 2.5f : 3f;
        return num;
    }
}
