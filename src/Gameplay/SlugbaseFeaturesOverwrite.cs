using MonoMod.RuntimeDetour;
using SlugBase;
using SlugBase.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShuqingRemix.Gameplay
{
    internal class SlugbaseFeaturesOverwrite
    {

        public static bool HideDataSlugcat(On.SlugcatStats.orig_HiddenOrUnplayableSlugcat orig, SlugcatStats.Name i)
        {
            return (orig(i) || i == ShuqingRemixFeatures.Shuqing_Data_Name);
        }

        public static void Hook()
        {
            // Hide fake player used for storing data.
            On.SlugcatStats.HiddenOrUnplayableSlugcat += HideDataSlugcat;
        }


        // Override the Slugbase features declared for the Shuqing's campaign in the original mod.
        public static void FeatureOverride()
        {
            ShuqingRemixFeatures.Logger.LogMessage("Data overwrite started from " + ShuqingRemixFeatures.Shuqing_Data_Name.ToString() + " to " + ShuqingRemixFeatures.Shuqing_Name.ToString());

            SlugBaseCharacter data;
            SlugBaseCharacter overwrite;

            bool dataExists = SlugBaseCharacter.TryGet(ShuqingRemixFeatures.Shuqing_Data_Name, out data);
            bool overwriteExists = SlugBaseCharacter.TryGet(ShuqingRemixFeatures.Shuqing_Name, out overwrite);

            if (dataExists && overwriteExists)
            {
                SetSlugbaseBool_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.AutoGrabFlies);
                SetSlugbaseBool_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.CanMaul);
                SetSlugbaseBool_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.HasDreams);

                SetSlugbaseInt_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.Karma);
                SetSlugbaseInt_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.KarmaCap);
                SetSlugbaseInt_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.FoodMin);
                SetSlugbaseInt_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.FoodMax);

                SetSlugbaseFloat_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.CycleLengthMin);
                SetSlugbaseFloat_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.CycleLengthMax);
                SetSlugbaseFloat_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.MaulDamage);

                SetSlugbaseIntArray_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.ThrowSkill);

                SetSlugbaseFloatArray_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.WeightMul);

                //SetSlugbaseStringArray_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.StartRoom); // DO NOT

                SetSlugbaseWorldState_PlayerFeature(data, overwrite, SlugBase.Features.GameFeatures.WorldState);

                SetSlugbaseDiet_PlayerFeature(data, overwrite, SlugBase.Features.PlayerFeatures.Diet);
            }
            else
            {
                if (!dataExists)
                ShuqingRemixFeatures.Logger.LogError("Data overwrite failed: SlugBaseCharacter " + ShuqingRemixFeatures.Shuqing_Data_Name.ToString() + " not found.");
                if (!overwriteExists)
                    ShuqingRemixFeatures.Logger.LogError("Data overwrite failed: SlugBaseCharacter " + ShuqingRemixFeatures.Shuqing_Name.ToString() + " not found.");
            }
        }

        public static void SetSlugbaseBool_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<bool> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: bool " + feature.ToString());

            if (datanew.Features.TryGet<bool>(feature, out bool result))
            {
                dataold.Features.Set(feature, JsonConverter.ToJsonAny(result));
                ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }

        }
        public static void SetSlugbaseInt_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<int> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: int " + feature.ToString());

            if (datanew.Features.TryGet<int>(feature, out int result))
            {
                dataold.Features.Set(feature, JsonConverter.ToJsonAny(result));
                ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }

        public static void SetSlugbaseFloat_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<float> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: float " + feature.ToString());

            if (datanew.Features.TryGet<float>(feature, out float result))
            {
                dataold.Features.Set(feature, JsonConverter.ToJsonAny(result));
                ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }

        public static void SetSlugbaseIntArray_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<int[]> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: int array " + feature.ToString());

            if (datanew.Features.TryGet<int[]>(feature, out int[] result))
            {
                try
                {
                    List<object> resultList = [];
                    for (int i = 0; i < result.Length; i++)
                    {
                        resultList.Add(result[i]);
                    }

                    dataold.Features.Set( feature, JsonConverter.ToJsonAny(resultList) );
                    ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
                }
                catch (Exception e)
                {
                    ShuqingRemixFeatures.Logger.LogError(e);
                }
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }
        public static void SetSlugbaseFloatArray_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<float[]> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: float array " + feature.ToString());

            if (datanew.Features.TryGet<float[]>(feature, out float[] result))
            {
                try
                {
                    List<object> resultList = [];
                    for (int i = 0; i < result.Length; i++)
                    {
                        resultList.Add(result[i]);
                    }

                    dataold.Features.Set(feature, JsonConverter.ToJsonAny(resultList));
                    ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
                }
                catch (Exception e)
                {
                    ShuqingRemixFeatures.Logger.LogError(e);
                }
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }

        public static void SetSlugbaseStringArray_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<string[]> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: string array " + feature.ToString());

            if (datanew.Features.TryGet<string[]>(feature, out string[] result))
            {
                try
                {
                    List<object> resultList = [];
                    for (int i = 0; i < result.Length; i++)
                    {
                        resultList.Add(result[i]);
                    }

                    dataold.Features.Set(feature, JsonConverter.ToJsonAny(resultList));
                    ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
                }
                catch (Exception e)
                {
                    ShuqingRemixFeatures.Logger.LogError(e);
                }
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }

        public static void SetSlugbaseDiet_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<SlugBase.DataTypes.Diet> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: SlugBase.DataTypes.Diet " + feature.ToString());

            if (datanew.Features.TryGet<SlugBase.DataTypes.Diet>(feature, out SlugBase.DataTypes.Diet result))
            {
                
                try
                {
                    Dictionary<string, object> resultDictionary = new Dictionary<string, object>();

                    // Ignore "base"; its attributes were already applied.
                    resultDictionary["corpses"] = result.Corpses;
                    resultDictionary["meat"] = result.Meat;
                    resultDictionary["plants"] = result.Plants;
                    Dictionary<string, object> overrides = new Dictionary<string, object>();

                    foreach (KeyValuePair<AbstractPhysicalObject.AbstractObjectType, float> keyValuePair in result.ObjectOverrides)
                    {
                        string key = keyValuePair.Key.ToString();
                        overrides[key] = keyValuePair.Value;
                    }
                    foreach (KeyValuePair<CreatureTemplate.Type, float> keyValuePair in result.CreatureOverrides)
                    {
                        string key = keyValuePair.Key.ToString();
                        overrides[key] = keyValuePair.Value;
                    }
                    resultDictionary["overrides"] = overrides;


                    dataold.Features.Set(feature, JsonConverter.ToJsonAny(resultDictionary));
                    ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
                }
                catch (Exception e)
                {
                    ShuqingRemixFeatures.Logger.LogError(e);
                }
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }

        public static void SetSlugbaseWorldState_PlayerFeature(SlugBaseCharacter datanew, SlugBaseCharacter dataold, SlugBase.Features.Feature<SlugcatStats.Timeline[]> feature)
        {
            ShuqingRemixFeatures.Logger.LogDebug("Beginning feature overwrite: SlugcatStats.Timeline array " + feature.ToString());

            if (datanew.Features.TryGet<SlugcatStats.Timeline[]>(feature, out SlugcatStats.Timeline[] result))
            {
                try
                {
                    List<object> resultList = [];
                    for (int i = 0; i < result.Length; i++)
                    {
                        resultList.Add(result[i].ToString());
                    }

                    dataold.Features.Set(feature, JsonConverter.ToJsonAny(resultList));
                    ShuqingRemixFeatures.Logger.LogDebug("Overwrite success: Set to " + result.ToString());
                }
                catch (Exception e)
                {
                    ShuqingRemixFeatures.Logger.LogError(e);
                }
            }
            else
            {
                ShuqingRemixFeatures.Logger.LogError("Overwrite failed: feature not found.");
            }
        }
    }
}
