using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Audio
{
	
	
	public static class AudioConstant
	{
	//Constraint region
public static string BEEPLONG2 = "BeepLong2";
public static string BEEPLONG1 = "BeepLong1";
public static string BG_MUSIC1 = "bg_music1";
public static string BULLET_FIRE = "Bullet fire";
public static string EXPLOSIONDIE = "ExplosionDie";
public static string CRESCENDAL_SLASH = "Crescendal Slash";
public static string MINEREXPLODE = "MinerExplode";
public static string ROCKET = "Rocket";
public static string THUNDER = "Thunder";
public static string CHARKRAM = "Charkram";
public static string BOMBARD = "Bombard";
public static string LASER = "Laser";
public static string SPIRITFLAMESHOWUP = "SpiritFlameShowUp";
public static string ENERGYPULSE = "EnergyPulse";
public static string B001_SKILL_1_PHASE_2 = "B001 skill 1 phase 2";
public static string B001_SKILL_1 = "B001 skill 1";
public static string B001_SKILL_2_PHASE_2 = "B001 skill 2 phase 2";
public static string B001_SKILL_3_PHASE_2 = "B001 Skill 3 phase 2";
public static string B001_SKILL_3 = "B001 skill 3";
public static string B002_SKILL_1_PHASE_1 = "B002 skill 1 Phase 1";
public static string B002_SKILL_1_PHASE_2 = "B002 skill 1 phase 2";
public static string B002_SKILL_2_PHASE_1 = "B002 skill 2 phase 1";
public static string B002_SKILL_2_PHASE_2 = "B002 skill 2 phase 2";
public static string B002_SKILL_3_PHASE_1 = "B002 skill 3 phase 1";
public static string B002_SKILL_3_PHASE_2 = "B002 skill 3 phase 2";
public static string B003_SKILL_1 = "B003 skill 1";
public static string B003_SKILL_2 = "B003 skill 2";
public static string B003_SKILL_3 = "B003 skill 3";
public static string B003_SKILL_4 = "B003 skill 4";
public static string B003_SKILL_5 = "B003 skill 5";
public static string B003_SKILL_6 = "B003 skill 6";
public static string B003_TRANSFORM = "B003 transform";
public static string B_001_SKILL_2 = "B_001 skill 2";
public static string EL005_EGG_EXPLOSE = "EL005 Egg explose";
public static string EL_001_SHOOT_AIM = "EL_001 Shoot_Aim";
public static string EL_001_SHOOT = "EL_001_Shoot";
public static string EL_003_SHOOT = "EL_003 Shoot";
public static string EL_004_DASH = "EL_004 dash";
public static string EL_005_SHOOT = "EL_005 Shoot";
public static string MB003_SKILL_1 = "MB003 skill 1";
public static string MB003_SKILL_2 = "MB003 skill 2";
public static string MB003_SKILL_3 = "MB003 skill 3";
public static string MB003_SKILL_4 = "MB003 skill 4";
public static string MB004_SKILL_1 = "MB004 skill 1";
public static string MB004_SKILL_2 = "MB004 skill 2";
public static string MB004_SKILL_3 = "MB004 skill 3";
public static string MB004_SKILL_4 = "MB004 skill 4";
public static string MB005_SKILL_1 = "MB005 skill 1";
public static string MB005_SKILL_2 = "MB005 skill 2";
public static string MB005_SKILL_3 = "MB005 skill 3";
public static string MB005_SKILL_4 = "MB005 skill 4";
public static string MB006_SKILL_1 = "MB006 skill 1";
public static string MB006_SKILL_2 = "MB006 skill 2";
public static string MB006_SKILL_3 = "MB006 skill 3";
public static string MB006_SKILL_4 = "MB006 skill 4";
public static string MB_001_SKILL_2_WING_SWORD = "MB_001 Skill 2 wing sword";
public static string MB_001_SKILL_3_ROCKET_BARRAGE = "MB_001 Skill 3 Rocket barrage";
public static string MB_001_SKILL_4 = "MB_001 Skill 4";
public static string MB_002_SKILL_1 = "MB_002 Skill 1";
public static string MB_002_SKILL_2 = "MB_002 skill 2";
public static string MB_002_SKILL_3 = "MB_002 skill 3";
public static string MB_002_SKILL_4 = "MB_002 skill 4";
public static string SAMPLE_47 = "Sample 47";
public static string EL_003_BULLET = "EL_003 Bullet";
public static string MB003_SKILL_1_WING = "MB003 skill 1 Wing";
public static string MB003_SKILL_3_INDICATOR = "MB003 skill 3 indicator";
public static string MB003_SKILL_4_BULLET = "MB003 skill 4 bullet";
public static string MB004_SKILL_1_BULLET = "MB004 skill 1 bullet";
public static string MB004_SKILL_2_LOOP = "MB004 skill 2 loop";
public static string MB004_SKILL_3_EXPLOSION = "MB004 skill 3 explosion";
public static string MB005_SKILL_1_HIT = "MB005 skill 1 hit";
public static string MB005_SKILL_2_HIT = "MB005 skill 2 hit";
public static string MB005_SKILL_3_HIT = "MB005 skill 3 hit";
public static string MB005_SKILL_4_HIT = "MB005 skill 4 hit";
public static string MB005_SKILL_POISON_AREA = "MB005 skill Poison Area";
public static string MB005_SKILL_POISON_AREA_APPEAR = "MB005 skill Poison Area appear";
public static string MB005_SKILL_3_WARNING = "MB005 skill 3 warning";
public static string MB_001_SKILL_1 = "MB_001 Skill 1";
public static string B_001_SKILL_2_AIM = "B_001 skill 2 aim";
public static string B001_SKILL_3_AIM = "B001 skill 3 aim";
public static string B001_SKILL_2_PHASE_2_LOOP = "B001 skill 2 phase 2 loop";
public static string B002_SKILL_1_PHASE_1_BULLET = "B002 skill 1 Phase 1 bullet";
public static string B002_SKILL_3_PHASE_1_EXPLOSION = "B002 skill 3 phase 1 explosion";
public static string B002_SKILL_2_PHASE_2_AIM = "B002 skill 2 phase 2 aim";
public static string MB006_SKILL_1_INDI = "MB006 skill 1 indi";
public static string MB006_SKILL_4_INDI = "MB006 skill 4 indi";
public static string MB006_SKILL_3_APPEAR = "MB006 skill 3 appear";
public static string B003_SKILL_2_AMMO = "B003 skill 2 ammo";
public static string B003_SKILL_3_ROTATE = "B003 skill 3 rotate";
public static string B003_SKILL_4_MOVE = "B003 skill 4 move";
public static string ABILITYCOLLECT_SFX = "AbilityCollect_Sfx";
public static string ASTEROIDDESTROY_SFX = "AsteroidDestroy_Sfx";
public static string ASTEROIDMOVE_SFX = "AsteroidMove_Sfx";
public static string BOSSDIE_SFX = "BossDie_Sfx";
public static string BUTTON_SFX = "Button_Sfx";
public static string CLEARWAVE_SFX = "ClearWave_Sfx";
public static string GOLDCOLLECT_SFX = "GoldCollect_Sfx";
public static string HEAL_SFX = "Heal_Sfx";
public static string LEVELUP_SFX = "Levelup_Sfx";
public static string LUCKYWHEEL_135_SFX = "LuckyWheel_135_Sfx";
public static string LUCKYWHEEL_APPEARREWARD_SFX = "LuckyWheel_AppearReward_Sfx";
public static string LUCKYWHEEL_SELECTED_VFX = "LuckyWheel_Selected_Vfx";
public static string LUCKYWHEEL_START_SFX = "LuckyWheel_Start_Sfx";
public static string LUCKYWHEEL_STOP_SFX = "LuckyWheel_Stop_Sfx";
public static string PLAYERHURT_SFX = "PlayerHurt_Sfx";
public static string POPUP_SFX = "Popup_Sfx";
public static string POWERUP_SFX = "PowerUp_Sfx";
public static string ROCKETCOLLECT_SFX = "RocketCollect_Sfx";
public static string WARNINGBOSS_SFX = "WarningBoss_Sfx";
public static string EL002_SHOT = "EL002 shot";
public static string B003_SKILL_2_LOOP = "B003 skill 2 loop";
public static string B003_SKILL_1_BIRTH = "B003 skill 1 birth";
public static string B003_SKILL_1_FLY = "B003 skill 1 fly";
public static string FROST_BREAK = "frost_break";
public static string LOSE_SFX = "Lose_Sfx";
public static string WIN_SFX = "Win_Sfx";

public static class MusicRegion 
{
  
}
//end region
	}
}