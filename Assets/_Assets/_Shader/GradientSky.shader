// Custom Sky Shader with Gradient Background and Clouds

Shader "Custom/GradientSkyWithClouds"
{
	Properties
	{
		_SkyColor("Sky Color", Color) = (0.4980392,0.7450981,1,1)
		_EquatorColor("Equator Color", Color) = (1,0.747,0,1)
		_GroundColor("Ground Color", Color) = (0.4980392,0.497,0,1)
		_EquatorHeight("Equator Height", Range( 0 , 1)) = 0.5
		_EquatorSmoothness("Equator Smoothness", Range( 0.01 , 1)) = 0.5

		[Toggle(_ENABLECLOUDS_ON)] _EnableClouds("Enable Clouds", Float) = 0
		[NoScaleOffset][Space(10)]_CloudsCubemap("Clouds Cubemap", CUBE) = "black" {}
		[Space(10)]_CloudsHeight("Clouds Height", Range( -0.5 , 0.5)) = 0
		_CloudsLightColor("Clouds Light Color", Color) = (1,1,1,1)
		_CloudsShadowColor("Clouds Shadow Color", Color) = (0.4980392,0.7450981,1,1)
		[Space(10)][Toggle(_ENABLECLOUDSROTATION_ON)] _EnableCloudsRotation("Enable Clouds Rotation", Float) = 0
		[Space(10)]_CloudsRotation("Clouds Rotation", Range( 0 , 360)) = 1
		_CloudsRotationAxis("Clouds Rotation Axis", Vector) = (0,1,0,0)
		_CloudsRotationSpeed("Clouds Rotation Speed", Float) = 0.5
	}
	
	SubShader
	{
		Tags { "RenderType"="Background" "Queue"="Background" "PreviewType"="Skybox" }
		LOD 100

		CGINCLUDE
		#pragma target 3.0
		ENDCG

		Blend Off
		AlphaToMask Off
		Cull Off
		ColorMask RGBA
		ZWrite Off
		ZTest LEqual

		Pass
		{
			Name "Unlit"

			CGPROGRAM

			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			#include "UnityShaderVariables.cginc"

			#pragma shader_feature_local _ENABLECLOUDS_ON
			#pragma shader_feature_local _ENABLECLOUDSROTATION_ON

			struct appdata
			{
				float4 vertex : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			
			struct v2f
			{
				float4 vertex : SV_POSITION;
				float3 VertexPos1239 : TEXCOORD0;
				float3 CloudsBase : TEXCOORD1;
				float3 CloudsRotated : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			uniform half4 _SkyColor;
			uniform half4 _EquatorColor;
			uniform half4 _GroundColor;
			uniform half _EquatorHeight;
			uniform half _EquatorSmoothness;
			uniform samplerCUBE _CloudsCubemap;
			uniform half4 _CloudsLightColor;
			uniform half4 _CloudsShadowColor;
			uniform float3 _CloudsRotationAxis;
			uniform half _CloudsRotation;
			uniform half _CloudsRotationSpeed;
			uniform half _CloudsHeight;

			v2f vert (appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				UNITY_TRANSFER_INSTANCE_ID(v, o);

				// Orthographic camera correction
				float lerpResult268 = lerp(1.0, (unity_OrthoParams.y / unity_OrthoParams.x), unity_OrthoParams.w);
				half CAMERA_MODE300 = lerpResult268;

				// Base normalized direction (no skybox rotation or offset)
				float3 normalizedBase = normalize(v.vertex.xyz);

				// Position used for gradient (no extra camera correction)
				o.VertexPos1239 = normalizedBase;

				// Clouds base position (with ortho correction on Y)
				float3 appendResult1129 = float3(normalizedBase.x, normalizedBase.y * CAMERA_MODE300, normalizedBase.z);
				o.CloudsBase = appendResult1129;

				// Clouds rotation calculation (unchanged from original)
				float3 normalizeResult46_g24 = normalize(_CloudsRotationAxis);
				half3 RotationAxis42_g24 = normalizeResult46_g24;
				half3 VertexPos40_g24 = appendResult1129;
				float dotResult48_g24 = dot(RotationAxis42_g24, VertexPos40_g24);
				float3 temp_output_47_0_g24 = (RotationAxis42_g24 * dotResult48_g24);
				float3 CPA50_g24 = temp_output_47_0_g24;
				half Angle44_g24 = 1.0;
				half3 VertexPos40_g25 = (CPA50_g24 + ((VertexPos40_g24 - CPA50_g24) * cos(Angle44_g24)) + (cross(RotationAxis42_g24, (VertexPos40_g24 - CPA50_g24)) * sin(Angle44_g24)));
				float3 appendResult74_g25 = (float3(0.0, VertexPos40_g25.y, 0.0));
				float3 VertexPosRotationAxis50_g25 = appendResult74_g25;
				float3 break84_g25 = VertexPos40_g25;
				float3 appendResult81_g25 = (float3(break84_g25.x, 0.0, break84_g25.z));
				float3 VertexPosOtherAxis82_g25 = appendResult81_g25;
				half Angle44_g25 = -radians((_CloudsRotation + (_Time.y * _CloudsRotationSpeed)));
				float3 temp_output_1378_19 = (VertexPosRotationAxis50_g25 + (VertexPosOtherAxis82_g25 * cos(Angle44_g25)) + (cross(float3(0,1,0), VertexPosOtherAxis82_g25) * sin(Angle44_g25)));
				o.CloudsRotated = temp_output_1378_19;

				float3 vertexValue = float3(0, 0, 0);
				#if ASE_ABSOLUTE_VERTEX_POS
				vertexValue = v.vertex.xyz;
				#endif
				v.vertex.xyz += vertexValue;
				o.vertex = UnityObjectToClipPos(v.vertex);

				return o;
			}
			
			fixed4 frag (v2f i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

				// Background gradient (Sky → Equator → Ground)
				half3 VertexPos1239 = i.VertexPos1239;
				float4 lerpResult180 = lerp(_GroundColor, _SkyColor, step(0.0, VertexPos1239.y));
				float temp_output_7_0_g28 = 0.0;
				float4 lerpResult288 = lerp(_EquatorColor, lerpResult180, pow(saturate(((abs(VertexPos1239.y) - temp_output_7_0_g28) / (_EquatorHeight - temp_output_7_0_g28))), (1.0 - _EquatorSmoothness)));
				half4 SKY218 = lerpResult288;

				// Clouds
				float3 vertexToFrag1222 = i.CloudsBase;
				float3 vertexToFrag1207 = i.CloudsRotated;
				#ifdef _ENABLECLOUDSROTATION_ON
				float3 staticSwitch1164 = vertexToFrag1207;
				#else
				float3 staticSwitch1164 = vertexToFrag1222;
				#endif
				float3 break245 = staticSwitch1164;
				float3 appendResult246 = (float3(break245.x, (break245.y + (_CloudsHeight * -1.0)), break245.z));
				float4 texCUBENode41 = texCUBE(_CloudsCubemap, appendResult246);
				float4 lerpResult101 = lerp(_CloudsShadowColor, _CloudsLightColor, texCUBENode41);
				half4 CLOUDS222 = lerpResult101;
				half CLOUDS_MASK1406 = texCUBENode41.a;
				float4 lerpResult227 = lerp(SKY218, CLOUDS222, CLOUDS_MASK1406);
				#ifdef _ENABLECLOUDS_ON
				float4 staticSwitch1120 = lerpResult227;
				#else
				float4 staticSwitch1120 = SKY218;
				#endif

				return staticSwitch1120;
			}
			ENDCG
		}
	}
}