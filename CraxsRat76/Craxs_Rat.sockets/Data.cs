using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using GeoIPCitys;
using Microsoft.VisualBasic;

namespace Craxs_Rat.sockets;

public sealed class Data
{
	[Obfuscation(Exclude = true)]
	public delegate void Delegatex(object ParametersObject);

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_39_HandelData : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal object _0024VB_0024Local_ParametersObject;

		internal _Closure_0024__39_002D1 _0024VB_0024ResumableLocal__0024VB_0024Closure__00240;

		internal byte[] _0024VB_0024ResumableLocal_bByte_00241;

		internal Array _0024VB_0024ResumableLocal_SizeData_00242;

		internal TcpClient _0024VB_0024ResumableLocal_Client_00243;

		internal string _0024VB_0024ResumableLocal_thesizes_00244;

		internal Array _0024VB_0024ResumableLocal_SPLByte_00245;

		internal string _0024VB_0024ResumableLocal_EncodString_00246;

		internal string _0024VB_0024ResumableLocal_getCase_00247;

		internal Exception _0024VB_0024ResumableLocal_ex_00248;

		internal string _0024S9;

		internal string _0024VB_0024ResumableLocal_THEDATA_002410;

		internal string[] _0024VB_0024ResumableLocal_getKey_002411;

		internal object[] _0024VB_0024ResumableLocal_obj_002412;

		internal string _0024VB_0024ResumableLocal_response_002413;

		internal string _0024VB_0024ResumableLocal_DataStatistics_002414;

		internal string[] _0024VB_0024ResumableLocal_newDataStatic_002415;

		internal Exception _0024VB_0024ResumableLocal_ex_002416;

		internal bool _0024VB_0024ResumableLocal_SCREEN_002417;

		internal object[] _0024VB_0024ResumableLocal_Obj_002418;

		internal string[] _0024VB_0024ResumableLocal_ar_002419;

		internal object[] _0024VB_0024ResumableLocal_obj_Upd_002420;

		internal string[] _0024VB_0024ResumableLocal_getKey_002421;

		internal object[] _0024VB_0024ResumableLocal_obj_002422;

		internal Exception _0024VB_0024ResumableLocal_ex_002423;

		internal object[] _0024VB_0024ResumableLocal_objFix_002424;

		internal Exception _0024VB_0024ResumableLocal_ex_002425;

		internal string _0024VB_0024ResumableLocal_injection_002426;

		internal List<object>.Enumerator _0024S27;

		internal object _0024VB_0024ResumableLocal_pl_002428;

		internal Array _0024VB_0024ResumableLocal_plg_002429;

		internal object[] _0024VB_0024ResumableLocal_obj_002430;

		internal string[] _0024VB_0024ResumableLocal_getKey_002431;

		internal object[] _0024VB_0024ResumableLocal_obj_002432;

		internal _Closure_0024__39_002D0 _0024VB_0024ResumableLocal__0024VB_0024Closure__002433;

		internal string[] _0024VB_0024ResumableLocal_getKEY_002434;

		internal Exception _0024VB_0024ResumableLocal_ex_002435;

		internal string[] _0024VB_0024ResumableLocal_identifiers_002436;

		internal Exception _0024VB_0024ResumableLocal_ex_002437;

		internal Exception _0024VB_0024ResumableLocal_ex_002438;

		internal object[] _0024VB_0024ResumableLocal_o_002439;

		internal object _0024VB_0024ResumableLocal_objs_002440;

		internal object[] _0024VB_0024ResumableLocal_arrayObjects_002441;

		internal object _0024VB_0024ResumableLocal_id_002442;

		internal bool _0024VB_0024ResumableLocal_flag_002443;

		internal Exception _0024VB_0024ResumableLocal_ex_002444;

		internal object[] _0024VB_0024ResumableLocal_objs_002445;

		internal Exception _0024VB_0024ResumableLocal_skip_002446;

		internal _Closure_0024__39_002D2 _0024VB_0024ResumableLocal__0024VB_0024Closure__002447;

		internal string[] _0024VB_0024ResumableLocal_screensize_002448;

		internal string _0024VB_0024ResumableLocal_mytargetfromid_002449;

		internal bool _0024VB_0024ResumableLocal_newupdate_002450;

		internal string _0024VB_0024ResumableLocal_handle_002451;

		internal string _0024VB_0024ResumableLocal_fix_002452;

		internal bool _0024VB_0024ResumableLocal_isTAG_002453;

		internal string _0024VB_0024ResumableLocal_newidf_002454;

		internal string[] _0024VB_0024ResumableLocal_arryip_002455;

		internal IEnumerable<ScreenShoter> _0024VB_0024ResumableLocal_cameraManagerForms_002456;

		internal int _0024S57;

		internal int _0024VB_0024ResumableLocal_i_002458;

		internal ScreenShoter _0024VB_0024ResumableLocal_targetsc_002459;

		internal Exception _0024VB_0024ResumableLocal_ex_002460;

		internal string[] _0024VB_0024ResumableLocal_spl_002461;

		internal object[] _0024VB_0024ResumableLocal_objs_002462;

		internal byte[] _0024VB_0024ResumableLocal_Byte__002463;

		internal byte[] _0024S64;

		internal Exception _0024VB_0024ResumableLocal_ex_002465;

		internal MemoryStream _0024VB_0024ResumableLocal_MS_002466;

		internal _Closure_0024__39_002D3 _0024VB_0024ResumableLocal__0024VB_0024Closure__002467;

		internal Bitmap _0024VB_0024ResumableLocal_img_002468;

		internal string _0024VB_0024ResumableLocal_isblack_002469;

		internal Exception _0024VB_0024ResumableLocal_ex_002470;

		internal Bitmap _0024VB_0024ResumableLocal_bmptosave_002471;

		internal int _0024VB_0024ResumableLocal_phone_hight_002472;

		internal int _0024VB_0024ResumableLocal_phone_width_002473;

		internal Exception _0024VB_0024ResumableLocal_ex_002474;

		internal Exception _0024VB_0024ResumableLocal_ex_002475;

		internal string _0024VB_0024ResumableLocal_handle_002476;

		internal ScreenReader _0024VB_0024ResumableLocal_ScRecorder_002477;

		internal TcpClient _0024VB_0024ResumableLocal_cClient_002478;

		internal string[] _0024VB_0024ResumableLocal_spl_002479;

		internal int _0024VB_0024ResumableLocal_chk0_002480;

		internal int _0024VB_0024ResumableLocal_chk1_002481;

		internal object[] _0024VB_0024ResumableLocal_objs_002482;

		internal string _0024VB_0024ResumableLocal_THEDATA_002483;

		internal Exception _0024VB_0024ResumableLocal_ex_002484;

		internal _Closure_0024__39_002D4 _0024VB_0024ResumableLocal__0024VB_0024Closure__002485;

		internal string _0024VB_0024ResumableLocal_handle_002486;

		internal TcpClient _0024VB_0024ResumableLocal_cClient_002487;

		internal string[] _0024VB_0024ResumableLocal_spl_002488;

		internal int _0024VB_0024ResumableLocal_chk0_002489;

		internal int _0024VB_0024ResumableLocal_chk1_002490;

		internal object[] _0024VB_0024ResumableLocal_objs_002491;

		internal _Closure_0024__39_002D5 _0024VB_0024ResumableLocal__0024VB_0024Closure__002492;

		internal byte[] _0024S93;

		internal byte[] _0024VB_0024ResumableLocal_Byte__002494;

		internal MemoryStream _0024VB_0024ResumableLocal_MS_002495;

		internal _Closure_0024__39_002D6 _0024VB_0024ResumableLocal__0024VB_0024Closure__002496;

		internal Bitmap _0024VB_0024ResumableLocal_img_002497;

		internal Exception _0024VB_0024ResumableLocal_ex_002498;

		internal string _0024VB_0024ResumableLocal_handle_002499;

		internal Auto_Clicker _0024VB_0024ResumableLocal_autoer_0024100;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024101;

		internal string[] _0024VB_0024ResumableLocal_Cordints_0024102;

		internal float _0024VB_0024ResumableLocal_x_0024103;

		internal float _0024VB_0024ResumableLocal_y_0024104;

		internal float _0024VB_0024ResumableLocal_w_0024105;

		internal float _0024VB_0024ResumableLocal_h_0024106;

		internal string[] _0024VB_0024ResumableLocal_Arrynames_0024107;

		internal string _0024VB_0024ResumableLocal_msg_0024108;

		internal Exception _0024VB_0024ResumableLocal_ex_0024109;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024110;

		internal int _0024S111;

		internal int _0024VB_0024ResumableLocal_index_0024112;

		internal Exception _0024VB_0024ResumableLocal_ex_0024113;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024114;

		internal Exception _0024VB_0024ResumableLocal_ex_0024115;

		internal string _0024VB_0024ResumableLocal_SPLall_0024116;

		internal string _0024VB_0024ResumableLocal_SPL_0024117;

		internal string _0024VB_0024ResumableLocal_filename_0024118;

		internal string _0024VB_0024ResumableLocal_handle_0024119;

		internal Keylogger _0024VB_0024ResumableLocal_keylogg_0024120;

		internal string[] _0024VB_0024ResumableLocal_base64log_0024121;

		internal string _0024VB_0024ResumableLocal_Alltext_0024122;

		internal string[] _0024S123;

		internal int _0024S124;

		internal string _0024VB_0024ResumableLocal_log_0024125;

		internal string _0024VB_0024ResumableLocal_rsult_0024126;

		internal string[] _0024VB_0024ResumableLocal_dat_0024127;

		internal Exception _0024VB_0024ResumableLocal_ex_0024128;

		internal string _0024VB_0024ResumableLocal_d_0024129;

		internal Exception _0024VB_0024ResumableLocal_ex_0024130;

		internal string _0024VB_0024ResumableLocal_SPL_0024131;

		internal string _0024VB_0024ResumableLocal_handle_0024132;

		internal Keylogger _0024VB_0024ResumableLocal_keylogg_0024133;

		internal string[] _0024VB_0024ResumableLocal_base64log_0024134;

		internal int _0024VB_0024ResumableLocal_smalnum_0024135;

		internal string _0024VB_0024ResumableLocal_Alltext_0024136;

		internal StringBuilder _0024VB_0024ResumableLocal_offlinetext_0024137;

		internal string _0024VB_0024ResumableLocal_prevustext_0024138;

		internal string[] _0024S139;

		internal int _0024S140;

		internal string _0024VB_0024ResumableLocal_log_0024141;

		internal string _0024VB_0024ResumableLocal_rsult_0024142;

		internal string[] _0024VB_0024ResumableLocal_dat_0024143;

		internal Exception _0024VB_0024ResumableLocal_ex_0024144;

		internal Exception _0024VB_0024ResumableLocal_ex_0024145;

		internal Exception _0024VB_0024ResumableLocal_ex_0024146;

		internal Exception _0024VB_0024ResumableLocal_ex_0024147;

		internal _Closure_0024__39_002D7 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024148;

		internal DataGridViewRow _0024VB_0024ResumableLocal_TargetRow_0024149;

		internal Exception _0024VB_0024ResumableLocal_ex_0024150;

		internal Exception _0024VB_0024ResumableLocal_ex_0024151;

		internal Exception _0024VB_0024ResumableLocal_ex_0024152;

		internal Exception _0024VB_0024ResumableLocal_ex_0024153;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024154;

		internal string[] _0024VB_0024ResumableLocal_arrystr_0024155;

		internal string[] _0024VB_0024ResumableLocal_apps_0024156;

		internal string[] _0024S157;

		internal int _0024S158;

		internal string _0024VB_0024ResumableLocal_app_0024159;

		internal _Closure_0024__39_002D8 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024160;

		internal _Closure_0024__39_002D9 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024161;

		internal IEnumerator _0024S162;

		internal DataRow _0024VB_0024ResumableLocal_row_0024163;

		internal IEnumerator _0024S164;

		internal DataColumn _0024VB_0024ResumableLocal_cell_0024165;

		internal string _0024VB_0024ResumableLocal_cellValue_0024166;

		internal Exception _0024VB_0024ResumableLocal_ex_0024167;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024168;

		internal _Closure_0024__39_002D13 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024169;

		internal string[] _0024VB_0024ResumableLocal_arryapps_0024170;

		internal string[] _0024S171;

		internal int _0024S172;

		internal string _0024VB_0024ResumableLocal_str_0024173;

		internal _Closure_0024__39_002D11 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024174;

		internal _Closure_0024__39_002D10 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024175;

		internal _Closure_0024__39_002D12 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024176;

		internal Exception _0024VB_0024ResumableLocal_ex_0024177;

		internal _Closure_0024__39_002D14 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024178;

		internal string[] _0024VB_0024ResumableLocal_data_0024179;

		internal string[] _0024VB_0024ResumableLocal_arry_0024180;

		internal string _0024VB_0024ResumableLocal_handle_0024181;

		internal snapsdownloader _0024VB_0024ResumableLocal_DownSnap_0024182;

		internal byte[] _0024VB_0024ResumableLocal_Byte__0024183;

		internal string _0024VB_0024ResumableLocal_downloadfolder_0024184;

		internal Exception _0024VB_0024ResumableLocal_ex_0024185;

		internal string _0024S186;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024187;

		internal string _0024VB_0024ResumableLocal_SaveFile_0024188;

		internal string _0024VB_0024ResumableLocal_All_0024189;

		internal string _0024VB_0024ResumableLocal_themesg_0024190;

		internal string _0024S191;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024192;

		internal string _0024VB_0024ResumableLocal_handle_0024193;

		internal Calls_Records _0024VB_0024ResumableLocal_recordform_0024194;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024195;

		internal string[] _0024VB_0024ResumableLocal_therecords_0024196;

		internal string _0024VB_0024ResumableLocal_filebase_0024197;

		internal string _0024VB_0024ResumableLocal_FileId_0024198;

		internal string _0024VB_0024ResumableLocal_filepath_0024199;

		internal IEnumerator _0024S200;

		internal DataGridViewRow _0024VB_0024ResumableLocal_r_0024201;

		internal Exception _0024VB_0024ResumableLocal_ex_0024202;

		internal Exception _0024VB_0024ResumableLocal_ex_0024203;

		internal Exception _0024VB_0024ResumableLocal_ex_0024204;

		internal string _0024VB_0024ResumableLocal_handle_0024205;

		internal PermissionsManager _0024VB_0024ResumableLocal_autoer_0024206;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024207;

		internal Exception _0024VB_0024ResumableLocal_ex_0024208;

		internal string _0024VB_0024ResumableLocal_handle_0024209;

		internal KeyboardManager _0024VB_0024ResumableLocal_autoer_0024210;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024211;

		internal Exception _0024VB_0024ResumableLocal_ex_0024212;

		internal string _0024VB_0024ResumableLocal_handle_0024213;

		internal Calls_Records _0024VB_0024ResumableLocal_recordform_0024214;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024215;

		internal string[] _0024VB_0024ResumableLocal_therecords_0024216;

		internal string[] _0024S217;

		internal int _0024S218;

		internal string _0024VB_0024ResumableLocal_record_0024219;

		internal string[] _0024VB_0024ResumableLocal_ary_0024220;

		internal string[] _0024VB_0024ResumableLocal_FIXNAMES_0024221;

		internal Exception _0024VB_0024ResumableLocal_ex_0024222;

		internal string _0024VB_0024ResumableLocal_base_0024223;

		internal Exception _0024VB_0024ResumableLocal_ex_0024224;

		internal string _0024VB_0024ResumableLocal_isfound_0024225;

		internal string[] _0024S226;

		internal int _0024S227;

		internal string _0024VB_0024ResumableLocal_f_0024228;

		internal Exception _0024VB_0024ResumableLocal_ex_0024229;

		internal string[] _0024VB_0024ResumableLocal_finaldata_0024230;

		internal string _0024VB_0024ResumableLocal_datecall_0024231;

		internal string _0024VB_0024ResumableLocal_callnumber_0024232;

		internal string _0024VB_0024ResumableLocal_status_0024233;

		internal Exception _0024VB_0024ResumableLocal_ex_0024234;

		internal Exception _0024VB_0024ResumableLocal_ex_0024235;

		internal Exception _0024VB_0024ResumableLocal_ex_0024236;

		internal _Closure_0024__39_002D15 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024237;

		internal string _0024VB_0024ResumableLocal_handle_0024238;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024239;

		internal string[] _0024VB_0024ResumableLocal_spl_0024240;

		internal object[] _0024VB_0024ResumableLocal_objs_0024241;

		internal string[] _0024VB_0024ResumableLocal_alldata_0024242;

		internal string _0024VB_0024ResumableLocal_sitename_0024243;

		internal string[] _0024VB_0024ResumableLocal_Targetdata_0024244;

		internal string _0024VB_0024ResumableLocal_Allmesages_0024245;

		internal string[] _0024S246;

		internal int _0024S247;

		internal string _0024VB_0024ResumableLocal_dat_0024248;

		internal string _0024VB_0024ResumableLocal_newsg_0024249;

		internal string _0024VB_0024ResumableLocal_savename_0024250;

		internal string[] _0024VB_0024ResumableLocal_foundedsites_0024251;

		internal string[] _0024S252;

		internal int _0024S253;

		internal string _0024VB_0024ResumableLocal_sit_0024254;

		internal string _0024VB_0024ResumableLocal_cleanname_0024255;

		internal Exception _0024VB_0024ResumableLocal_ex_0024256;

		internal string _0024VB_0024ResumableLocal_userdata_0024257;

		internal string[] _0024VB_0024ResumableLocal_alldata_0024258;

		internal string[] _0024S259;

		internal int _0024S260;

		internal string _0024VB_0024ResumableLocal_sdata_0024261;

		internal _Closure_0024__39_002D16 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024262;

		internal string[] _0024VB_0024ResumableLocal_singler_0024263;

		internal _Closure_0024__39_002D17 _0024VB_0024ResumableLocal__0024VB_0024Closure__0024264;

		internal string[] _0024VB_0024ResumableLocal_singler_0024265;

		internal string _0024VB_0024ResumableLocal_newmsg_0024266;

		internal Image _0024VB_0024ResumableLocal_webimage_0024267;

		internal Image _0024VB_0024ResumableLocal_tosave_0024268;

		internal Exception _0024VB_0024ResumableLocal_ex_0024269;

		internal string _0024VB_0024ResumableLocal_handle_0024270;

		internal Faker _0024VB_0024ResumableLocal_Faker_0024271;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024272;

		internal object[] _0024VB_0024ResumableLocal_objects_0024273;

		internal Exception _0024VB_0024ResumableLocal_ex_0024274;

		internal string _0024VB_0024ResumableLocal_handle_0024275;

		internal WebViewMonitor _0024VB_0024ResumableLocal_Faker_0024276;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024277;

		internal Label _0024S278;

		internal Exception _0024VB_0024ResumableLocal_ex_0024279;

		internal string _0024VB_0024ResumableLocal_THEDATA_0024280;

		internal string[] _0024VB_0024ResumableLocal_response_0024281;

		internal string _0024VB_0024ResumableLocal_TargetClientaddress_0024282;

		internal string[] _0024VB_0024ResumableLocal_sizes_0024283;

		internal Client _0024VB_0024ResumableLocal_targetclient_0024284;

		internal string _0024VB_0024ResumableLocal_address_0024285;

		internal string _0024VB_0024ResumableLocal_handle_0024286;

		internal CameraManager _0024VB_0024ResumableLocal_CameraManager_0024287;

		internal TcpClient _0024VB_0024ResumableLocal_cClients_0024288;

		internal Exception _0024VB_0024ResumableLocal_ex_0024289;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024290;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024291;

		internal string _0024VB_0024ResumableLocal_handle_0024292;

		internal CallsManager _0024VB_0024ResumableLocal_CallsManager_0024293;

		internal int _0024VB_0024ResumableLocal_Counter_0024294;

		internal string[] _0024S295;

		internal int _0024S296;

		internal string _0024VB_0024ResumableLocal_ea_0024297;

		internal string[] _0024VB_0024ResumableLocal_ay_0024298;

		internal string _0024VB_0024ResumableLocal_getPath_0024299;

		internal string _0024S300;

		internal int _0024VB_0024ResumableLocal_id_0024301;

		internal Exception _0024VB_0024ResumableLocal_ex_0024302;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024303;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024304;

		internal string _0024VB_0024ResumableLocal_handle_0024305;

		internal SMSManager _0024VB_0024ResumableLocal_SMSManager_0024306;

		internal string _0024VB_0024ResumableLocal_path_0024307;

		internal int _0024VB_0024ResumableLocal_Counter_0024308;

		internal string[] _0024S309;

		internal int _0024S310;

		internal string _0024VB_0024ResumableLocal_ea_0024311;

		internal string[] _0024VB_0024ResumableLocal_ay_0024312;

		internal int _0024VB_0024ResumableLocal_idRow_0024313;

		internal Exception _0024VB_0024ResumableLocal_ex_0024314;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024315;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024316;

		internal string _0024VB_0024ResumableLocal_handle_0024317;

		internal ContactsManager _0024VB_0024ResumableLocal_ContactsManager_0024318;

		internal int _0024VB_0024ResumableLocal_Counter_0024319;

		internal string[] _0024S320;

		internal int _0024S321;

		internal string _0024VB_0024ResumableLocal_ea_0024322;

		internal string[] _0024VB_0024ResumableLocal_ay_0024323;

		internal int _0024VB_0024ResumableLocal_id_0024324;

		internal Exception _0024VB_0024ResumableLocal_ex_0024325;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024326;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024327;

		internal string _0024VB_0024ResumableLocal_handle_0024328;

		internal FileManager _0024VB_0024ResumableLocal_FileManager_0024329;

		internal int _0024VB_0024ResumableLocal_idx_0024330;

		internal int _0024VB_0024ResumableLocal_Counter_0024331;

		internal string[] _0024S332;

		internal int _0024S333;

		internal string _0024VB_0024ResumableLocal_ea_0024334;

		internal string[] _0024VB_0024ResumableLocal_ay_0024335;

		internal string _0024VB_0024ResumableLocal_exType_0024336;

		internal string _0024VB_0024ResumableLocal_ti_0024337;

		internal string _0024VB_0024ResumableLocal_ne_0024338;

		internal string _0024VB_0024ResumableLocal_FileSize_0024339;

		internal string _0024VB_0024ResumableLocal_Extens_0024340;

		internal FileInfo _0024VB_0024ResumableLocal_info_0024341;

		internal Exception _0024VB_0024ResumableLocal_ex_0024342;

		internal int _0024VB_0024ResumableLocal_id_0024343;

		internal string _0024VB_0024ResumableLocal_thekey_0024344;

		internal string _0024VB_0024ResumableLocal_thepath_0024345;

		internal Exception _0024VB_0024ResumableLocal_ex_0024346;

		internal Exception _0024VB_0024ResumableLocal_ex_0024347;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024348;

		internal string[] _0024VB_0024ResumableLocal_casedata_0024349;

		internal string _0024VB_0024ResumableLocal_Targetuuid_0024350;

		internal string _0024VB_0024ResumableLocal_nameFolder_0024351;

		internal string _0024VB_0024ResumableLocal_client_Download_path_0024352;

		internal IEnumerator _0024S353;

		internal Form _0024VB_0024ResumableLocal_frm_0024354;

		internal int _0024VB_0024ResumableLocal_start_0024355;

		internal string _0024VB_0024ResumableLocal_down_0024356;

		internal string _0024VB_0024ResumableLocal_usrfiles_0024357;

		internal FileManager _0024VB_0024ResumableLocal_FileManagerDown_0024358;

		internal int _0024VB_0024ResumableLocal_start_0024359;

		internal string _0024VB_0024ResumableLocal_FName_0024360;

		internal string[] _0024VB_0024ResumableLocal_FIXNAMES_0024361;

		internal string _0024VB_0024ResumableLocal_FPath_0024362;

		internal string _0024VB_0024ResumableLocal_FSize_0024363;

		internal int _0024VB_0024ResumableLocal_rowid_0024364;

		internal FileStream _0024VB_0024ResumableLocal_TheStream_0024365;

		internal long _0024VB_0024ResumableLocal__stream_0024366;

		internal long _0024VB_0024ResumableLocal_TotalSize_0024367;

		internal Exception _0024VB_0024ResumableLocal_ex_0024368;

		internal string[] _0024VB_0024ResumableLocal_casedata_0024369;

		internal string _0024VB_0024ResumableLocal_Targetuuid_0024370;

		internal string _0024VB_0024ResumableLocal_usrfiles_0024371;

		internal FileManager _0024VB_0024ResumableLocal_FileManagerDown_0024372;

		internal IEnumerator _0024S373;

		internal DataGridViewRow _0024VB_0024ResumableLocal_ro_0024374;

		internal string _0024VB_0024ResumableLocal_Filenamess_0024375;

		internal object _0024VB_0024ResumableLocal_mydata_0024376;

		internal FileStream _0024VB_0024ResumableLocal_FSTREAM_0024377;

		internal long _0024VB_0024ResumableLocal_FSSIZE_0024378;

		internal Exception _0024VB_0024ResumableLocal_ex_0024379;

		internal Exception _0024VB_0024ResumableLocal_ex_0024380;

		internal long _0024VB_0024ResumableLocal_TotalSize_0024381;

		internal string _0024VB_0024ResumableLocal_down_0024382;

		internal byte[] _0024VB_0024ResumableLocal_Byte__0024383;

		internal Exception _0024VB_0024ResumableLocal_exe_0024384;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024385;

		internal string _0024VB_0024ResumableLocal_handle_0024386;

		internal Upload _0024VB_0024ResumableLocal_Upload_0024387;

		internal Exception _0024VB_0024ResumableLocal_ex_0024388;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024389;

		internal object[] _0024VB_0024ResumableLocal_ob_0024390;

		internal Client _0024VB_0024ResumableLocal_clas_0024391;

		internal string _0024VB_0024ResumableLocal_handle_0024392;

		internal Microphone _0024VB_0024ResumableLocal_Microphone_0024393;

		internal Exception _0024VB_0024ResumableLocal_ex_0024394;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024395;

		internal object[] _0024VB_0024ResumableLocal_ob_0024396;

		internal string _0024VB_0024ResumableLocal_handle_0024397;

		internal Microphone _0024VB_0024ResumableLocal_Microphone_0024398;

		internal Exception _0024VB_0024ResumableLocal_ex_0024399;

		internal byte[] _0024VB_0024ResumableLocal_Byte__0024400;

		internal Exception _0024VB_0024ResumableLocal_ex_0024401;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024402;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024403;

		internal string _0024VB_0024ResumableLocal_handle_0024404;

		internal ShellTerminal _0024VB_0024ResumableLocal_ShellTerminal_0024405;

		internal bool _0024VB_0024ResumableLocal_isLine_0024406;

		internal string _0024VB_0024ResumableLocal_EV_0024407;

		internal int _0024VB_0024ResumableLocal_Counter_0024408;

		internal string[] _0024S409;

		internal int _0024S410;

		internal string _0024VB_0024ResumableLocal_ea_0024411;

		internal Exception _0024VB_0024ResumableLocal_ex_0024412;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024413;

		internal string _0024VB_0024ResumableLocal_handle_0024414;

		internal LocationManager _0024VB_0024ResumableLocal_LocationManager_0024415;

		internal string _0024VB_0024ResumableLocal_get_style_0024416;

		internal Exception _0024VB_0024ResumableLocal_ex_0024417;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024418;

		internal string[] _0024VB_0024ResumableLocal_casedata_0024419;

		internal string _0024VB_0024ResumableLocal_Targetuuid_0024420;

		internal byte[] _0024VB_0024ResumableLocal_Byte_compressd_0024421;

		internal MemoryStream _0024VB_0024ResumableLocal_MS_0024422;

		internal Image _0024VB_0024ResumableLocal_img_0024423;

		internal Bitmap _0024VB_0024ResumableLocal__image_0024424;

		internal string _0024VB_0024ResumableLocal_Thepath_is_0024425;

		internal string _0024VB_0024ResumableLocal_down_0024426;

		internal IEnumerator _0024S427;

		internal Form _0024VB_0024ResumableLocal_frm_0024428;

		internal FileManager _0024VB_0024ResumableLocal_Target_form_0024429;

		internal Exception _0024VB_0024ResumableLocal_ex_0024430;

		internal Exception _0024VB_0024ResumableLocal_ex_0024431;

		internal Exception _0024VB_0024ResumableLocal_ex_0024432;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024433;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024434;

		internal string _0024VB_0024ResumableLocal_handle_0024435;

		internal Applications _0024VB_0024ResumableLocal_Applications_0024436;

		internal int _0024VB_0024ResumableLocal_Counter_0024437;

		internal string[] _0024S438;

		internal int _0024S439;

		internal string _0024VB_0024ResumableLocal_ea_0024440;

		internal string[] _0024VB_0024ResumableLocal_ay_0024441;

		internal string _0024VB_0024ResumableLocal_getPath_0024442;

		internal string _0024S443;

		internal Image _0024VB_0024ResumableLocal_appicon_0024444;

		internal int _0024VB_0024ResumableLocal_index_0024445;

		internal Exception _0024VB_0024ResumableLocal_ex_0024446;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024447;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024448;

		internal string _0024VB_0024ResumableLocal_handle_0024449;

		internal Editor _0024VB_0024ResumableLocal_Editor_0024450;

		internal Exception _0024VB_0024ResumableLocal_ex_0024451;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024452;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024453;

		internal string _0024VB_0024ResumableLocal_handle_0024454;

		internal AccountManager _0024VB_0024ResumableLocal_AccountManager_0024455;

		internal int _0024VB_0024ResumableLocal_Counter_0024456;

		internal string _0024VB_0024ResumableLocal_getPath_0024457;

		internal string[] _0024S458;

		internal int _0024S459;

		internal string _0024VB_0024ResumableLocal_ea_0024460;

		internal string[] _0024VB_0024ResumableLocal_ay_0024461;

		internal Exception _0024VB_0024ResumableLocal_ex_0024462;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024463;

		internal string _0024VB_0024ResumableLocal_handle_0024464;

		internal information _0024VB_0024ResumableLocal_information_0024465;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024466;

		internal int _0024VB_0024ResumableLocal_rowID_0024467;

		internal DataGridViewComboBoxCell _0024VB_0024ResumableLocal_cell_0024468;

		internal List<string> _0024VB_0024ResumableLocal_ListItems_0024469;

		internal int _0024S470;

		internal int _0024VB_0024ResumableLocal_vul0_0024471;

		internal Exception _0024VB_0024ResumableLocal_ex_0024472;

		internal int _0024S473;

		internal int _0024VB_0024ResumableLocal_vul0_0024474;

		internal Exception _0024VB_0024ResumableLocal_ex_0024475;

		internal int _0024S476;

		internal int _0024VB_0024ResumableLocal_vul0_0024477;

		internal Exception _0024VB_0024ResumableLocal_ex_0024478;

		internal int _0024S479;

		internal int _0024VB_0024ResumableLocal_vul0_0024480;

		internal Exception _0024VB_0024ResumableLocal_ex_0024481;

		internal string[] _0024VB_0024ResumableLocal_modes_0024482;

		internal string _0024VB_0024ResumableLocal_getmode_0024483;

		internal string[] _0024S484;

		internal int _0024S485;

		internal string _0024VB_0024ResumableLocal_m_0024486;

		internal Exception _0024VB_0024ResumableLocal_ex_0024487;

		internal string[] _0024VB_0024ResumableLocal_modeWiFi_0024488;

		internal string _0024VB_0024ResumableLocal_getmodeWIFI_0024489;

		internal string[] _0024S490;

		internal int _0024S491;

		internal string _0024VB_0024ResumableLocal_m_0024492;

		internal Exception _0024VB_0024ResumableLocal_ex_0024493;

		internal IEnumerator<DataGridView> _0024S494;

		internal DataGridView _0024VB_0024ResumableLocal_gr_0024495;

		internal int _0024S496;

		internal int _0024VB_0024ResumableLocal_i_0024497;

		internal DataSet _0024VB_0024ResumableLocal_DS_0024498;

		internal Exception _0024VB_0024ResumableLocal_ex_0024499;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024500;

		internal string _0024VB_0024ResumableLocal_handle_0024501;

		internal Keylogger _0024VB_0024ResumableLocal_keylogg_0024502;

		internal int _0024VB_0024ResumableLocal_flag_0024503;

		internal string[] _0024VB_0024ResumableLocal_dataarry_0024504;

		internal string _0024VB_0024ResumableLocal_is_on_0024505;

		internal string[] _0024VB_0024ResumableLocal_Allnames_0024506;

		internal Exception _0024VB_0024ResumableLocal_ex_0024507;

		internal object[] _0024VB_0024ResumableLocal_objs_0024508;

		internal string[] _0024S509;

		internal int _0024S510;

		internal string _0024VB_0024ResumableLocal_name_0024511;

		internal Exception _0024VB_0024ResumableLocal_ex_0024512;

		internal Exception _0024VB_0024ResumableLocal_ex_0024513;

		internal string[] _0024VB_0024ResumableLocal_arryiconandkey_0024514;

		internal string _0024VB_0024ResumableLocal_state_0024515;

		internal string _0024VB_0024ResumableLocal_getPath_0024516;

		internal Image _0024VB_0024ResumableLocal_appicon_0024517;

		internal int _0024VB_0024ResumableLocal_id_0024518;

		internal Exception _0024VB_0024ResumableLocal_ex_0024519;

		internal Exception _0024VB_0024ResumableLocal_ex_0024520;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024521;

		internal string[] _0024VB_0024ResumableLocal_SPL_lines_0024522;

		internal string[] _0024VB_0024ResumableLocal_SPLArry_0024523;

		internal string _0024VB_0024ResumableLocal_handle_0024524;

		internal AppsProperties _0024VB_0024ResumableLocal_AppsProperties_0024525;

		internal Image _0024VB_0024ResumableLocal_image_0024526;

		internal Control _0024VB_0024ResumableLocal_c0_0024527;

		internal Control _0024VB_0024ResumableLocal_c1_0024528;

		internal Control _0024VB_0024ResumableLocal_c2_0024529;

		internal Control _0024VB_0024ResumableLocal_c3_0024530;

		internal Control _0024VB_0024ResumableLocal_c4_0024531;

		internal string[] _0024S532;

		internal int _0024S533;

		internal string _0024VB_0024ResumableLocal_Permissions_0024534;

		internal Label _0024VB_0024ResumableLocal_lab_0024535;

		internal Exception _0024VB_0024ResumableLocal_ex_0024536;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024537;

		internal string _0024VB_0024ResumableLocal_handle_0024538;

		internal ClipboardManager _0024VB_0024ResumableLocal_ClipboardManager_0024539;

		internal Exception _0024VB_0024ResumableLocal_ex_0024540;

		internal string[] _0024VB_0024ResumableLocal_SPL_0024541;

		internal object[] _0024VB_0024ResumableLocal_obj_Upd_0024542;

		internal Exception _0024VB_0024ResumableLocal_skip_0024543;

		internal Exception _0024VB_0024ResumableLocal_ex_0024544;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public VB_0024StateMachine_39_HandelData()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal void MoveNext()
		{
			throw new Exception("禁");
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_39_HandelData()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D0
	{
		public string[] _0024VB_0024Local_SPL;

		public _Closure_0024__39_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D0(_Closure_0024__39_002D0 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__1()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__2()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D0()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D1
	{
		public Client _0024VB_0024Local_ClassClient;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D1(_Closure_0024__39_002D1 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__10()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__13()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D1()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D10
	{
		public string[] _0024VB_0024Local_collect;

		public string _0024VB_0024Local_Appname;

		public string[] _0024VB_0024Local_datesandinfo;

		public _Closure_0024__39_002D11 _0024VB_0024NonLocal__0024VB_0024Closure_10;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D10(_Closure_0024__39_002D10 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__14()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D10()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D11
	{
		public string _0024VB_0024Local_HasRecords;

		public _Closure_0024__39_002D13 _0024VB_0024NonLocal__0024VB_0024Closure_9;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D11(_Closure_0024__39_002D11 arg0)
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D11()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D12
	{
		public snapsdownloader _0024VB_0024Local_DownSnap;

		public string _0024VB_0024Local_handle;

		public _Closure_0024__39_002D13 _0024VB_0024NonLocal__0024VB_0024Closure_11;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D12(_Closure_0024__39_002D12 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__15()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D12()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D13
	{
		public string[] _0024VB_0024Local_arry2;

		public _Closure_0024__39_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_8;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D13(_Closure_0024__39_002D13 arg0)
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D13()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D14
	{
		public string _0024VB_0024Local_appname;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D14(_Closure_0024__39_002D14 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__16()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__17()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D14()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D15
	{
		public WebViewMonitor _0024VB_0024Local_BrowserMonitor;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D15(_Closure_0024__39_002D15 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__18()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__19()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__20()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D15()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D16
	{
		public string _0024VB_0024Local_name;

		public string _0024VB_0024Local_lnk;

		public string _0024VB_0024Local_id;

		public _Closure_0024__39_002D15 _0024VB_0024NonLocal__0024VB_0024Closure_12;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D16(_Closure_0024__39_002D16 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__21()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D16()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D17
	{
		public string _0024VB_0024Local_name;

		public string _0024VB_0024Local_lnk;

		public string _0024VB_0024Local_id;

		public _Closure_0024__39_002D15 _0024VB_0024NonLocal__0024VB_0024Closure_13;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D17(_Closure_0024__39_002D17 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__22()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D17()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D2
	{
		public ScreenShoter _0024VB_0024Local_Screener;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D2(_Closure_0024__39_002D2 arg0)
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D2()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D3
	{
		public Bitmap _0024VB_0024Local_bmp;

		public _Closure_0024__39_002D2 _0024VB_0024NonLocal__0024VB_0024Closure_3;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D3(_Closure_0024__39_002D3 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__4()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__5()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D3()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D4
	{
		public ScreenReaderV2 _0024VB_0024Local_ScRecorder;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D4(_Closure_0024__39_002D4 arg0)
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D4()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D5
	{
		public string[] _0024VB_0024Local_theData;

		public _Closure_0024__39_002D4 _0024VB_0024NonLocal__0024VB_0024Closure_4;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D5(_Closure_0024__39_002D5 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__6()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D5()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D6
	{
		public Bitmap _0024VB_0024Local_bmp;

		public _Closure_0024__39_002D5 _0024VB_0024NonLocal__0024VB_0024Closure_5;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D6(_Closure_0024__39_002D6 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__7()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D6()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D7
	{
		public string[] _0024VB_0024Local_SPL;

		public _Closure_0024__39_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_6;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D7(_Closure_0024__39_002D7 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__8()
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__9()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D7()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D8
	{
		public string[] _0024VB_0024Local_appinfo;

		public _Closure_0024__39_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_7;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D8(_Closure_0024__39_002D8 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__11()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D8()
		{
			NETShieldRT.Execute();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__39_002D9
	{
		public string[] _0024VB_0024Local_arrystr;

		public VB_0024AnonymousDelegate_0 _0024I12;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _Closure_0024__39_002D9(_Closure_0024__39_002D9 arg0)
		{
			throw new Exception("禁");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		internal void _Lambda_0024__12()
		{
			throw new Exception("禁");
		}

		static _Closure_0024__39_002D9()
		{
			NETShieldRT.Execute();
		}
	}

	public static string Sessionkey;

	public static string GlobalKey1;

	public static string GlobalKey2;

	public static string GlobalKey3;

	public static Dictionary<string, Client> _clientRowIndices;

	public static object SyncWorkerRemove;

	public static object Lockactive;

	public static bool Echoed;

	public static Collection SyncClientsOnline;

	public static object SyncRequestsReceiver;

	public static object SyncListWorker;

	public static object SyncWorkerRequests;

	public static object SyncDataHandel;

	public static object SyncNotifications;

	public static string SPL_SOCKET;

	public static string SPL_DATA;

	public static string SPL_LINE;

	public static string SPL_ARRAY;

	public static CraxsRatMain MainForm;

	public static Client LastClient;

	public static GeoIP GeoIP0;

	public static string password;

	public static ImageList imageFlags;

	public static string Thumbs;

	private static Collection imageListLarge;

	public static Collection ClientsOnline;

	public static string Filenamethum;

	public static InfoClass cityclass;

	public static bool Cameraison;

	public static Collection LockRemoveCard;

	public static string THEKEY;

	public static string JK;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Data()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CraxsRatkfvuiorkenfudpajrsnCraxsRatsuhsdkax()
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Data()
	{
		/*calli with instance method signature not supportd*/;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string Dir(string uuid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string CheckAndReplaceIllegalChars(string path)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void LOGIT(Client Client, string Status, Bitmap flag)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(VB_0024StateMachine_39_HandelData))]
	[DebuggerStepThrough]
	public static void HandelData(object ParametersObject)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string CheckforSnap(string getCase)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void SaveVideo(string thumbs, string Filename, Image img)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void StartCamer(Client classClient, string encodString, Array sPLByte, TcpClient client)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string checkforINFO(string thecase)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string checkforDB(string thecase)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string checkforview(string thecase)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string CheckforSCv2(string thecase)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static DataGridViewCell[] Search(string value, DataGridView grDataGrid)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object[] CraxsRatkfvuiorkenfudpajrsnCraxsRatsxsquyi(string ParametersUUID, Client Clasclient)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DataGridViewRow GetTherow(string UUID)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool isoldclient(string UUID)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object[] GetCollection(string ID)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Image Effect(Image img)
	{
		throw new Exception("禁");
	}
}
