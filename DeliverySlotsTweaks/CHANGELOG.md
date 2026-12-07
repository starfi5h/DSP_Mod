## Changelog

#### v1.5.20 (DSP-0.10.35.29659)
- Add Project Orbital Ring compatibility for auto-replenish (credit: varazir)  

#### v1.5.19 (DSP-0.10.35.29088)
- Update UXAssist compat to v1.6.0  
- Update CheatEnabler compat to v2.4.5  

#### v1.5.18 (DSP-0.10.35.29057)
- Adapt to game version 0.10.35.29057. No longer supports 0.10.34 and below versions    

----

#### v1.5.17 (DSP-0.10.34.28470)
- Fix item disappearance bug in fast fill when required count is greater than count in inventory and logistics backpack slot is empty.  

#### v1.5.16 (DSP-0.10.33.27026)
- Fix issue that using foundation blueprint doesn't cost foundations in logistic slots
- `UseLogisticSlots` functions will not apply when FractionateEverything mod is present to fix compatibility.  
- Some configs can be changed by configuration manager in real-time  

#### v1.5.15 (DSP-0.10.33.26941)
- Adapt to game version 0.10.33.26941. No longer supports 0.10.32 and below versions  
- Fix error when auto place foundation

----

#### v1.5.14
- Fix architect mode doesn't initial after loading the game when enable by other mods.  

#### v1.5.13
- Add UXAssist compat for auto-config logistic stations (v1.3.6)  

#### v1.5.12 (DSP-0.10.32.25779)
- Adapt to game version 0.10.32.25779  

#### v1.5.11 (DSP-0.10.32.25712)  
- Fix placing a blueprint while the required buildings are in the delivery slots causes white holograms instead of green ones.  
- Add CheatEnabler compat to v2.3.27  

#### v1.5.10 (DSP-0.10.32.25496)
- Fix error when laying foundations in blueprint mode.  

#### v1.5.9 (DSP-0.10.31.24646)
- Adapt to game version 0.10.31.24646  

<details>
<summary>Previous Changelog</summary>

#### v1.5.8
\- Remove CheatEnabler compat  

#### v1.5.7 (DSP-0.10.30.23430)
\- Update CheatEnabler compat to v2.3.26  

#### v1.5.6 (DSP-0.10.29.22015)
\- Add BlueprintTweaks v1.6.4 compat for allowing foundation blueprint to use delivery slots.  

#### v1.5.5
\- Add upper limit to StackSizeMultiplier(1M) and PlayerPackageStackSize(1,000M).  

#### v1.5.4
\- Add config `AutoRefillWarper`.  

#### v1.5.3 (DSP-0.10.29.21950)  
\- Add config `EnableFastReplicator`.  

#### v1.5.2 (DSP-0.10.29.21904)
\- Fix that rebuilding doesn't take item in delivery slots.  

#### v1.5.1 (DSP-0.10.29.28154)
\- Fix for drone logic code refactor.  
\- Remove config `EnableHologram`  
\- Add Auxilaryfunction v2.5.1 compat for auto fly to unfinished bulding.  

#### v1.5.0 (DSP-0.10.28.21308)
\- Add config `EnableHologram`, `EnableArchitectMode`. Default are false.  
\- Update NebulaAPI compat version to 2.0.0 (pre-release version)  

#### v1.4.2 (DSP-0.10.28.21172)
\- Add config `SortToDelieverySlots`. Default is false.  

#### v1.4.1 (DSP-0.10.28.21172)
\- Move item into delivery slots before sorting.  
\- Add compat to UnlimitedFoundations, Infinitefoundations  
\- `UseLogisticSlots` now support upgarde, instant manual build, turrent hand fill.  

#### v1.4.0 (DSP-0.10.28.21014)
\- Add config option `AutoRefillFuel`  
\- Support `UseLogisticSlots` for ammo refill and removing enemy base.  
\- Fix a bug that pinned inventory slots don't apply to new stack size.  
\- Fix a bug that some delivery slots aren't detected after storage size upgrade.  

v1.3.1 - Fix stack size overwirte gets reset after setting the item filter.  
v1.3.0 - Support DSP-0.10.28.20779, upgrade compats.  
v1.2.3 - Fix Nebula, Multfunction_mod, CheatEnabler(v2.2.7) compat.  
v1.2.2 - UseLogisticSlots for blueprint paste. Add Multifunction_mod(ArchitectMode), RebindBuildBar compat.  
v1.2.1 - UseLogisticSlots for Auto Replenish. Add Nebula compat.  
v1.2.0 - Add `UseLogisticSlots`, `StackMultiplier` config options. Add CheatEnabler(ArchitectMode) compat.  
v1.1.1 - Apply `StackSize` setting to fuel chamber and warper slot.  
v1.1.0 - Add `StackSize` config option. Now can apply mod config changes in game settings.  
v1.0.1 - Fix a bug that some logistics  solts are not usable.  
v1.0.0 - Initial release. (DSP-0.9.27.15466)  

</details>