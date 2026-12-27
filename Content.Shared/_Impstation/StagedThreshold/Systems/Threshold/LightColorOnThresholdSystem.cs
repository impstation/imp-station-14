// using System.Numerics;
// using Content.Shared._Impstation.StagedThreshold.Components.Threshold;

// namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

// public sealed partial class LightColorOnThresholdSystem : BaseXOnThresholdSystem<LightColorOnThresholdComponent>
// {
//     [Dependency] private readonly SharedPointLightSystem _light = default!;

//     protected override void OnThresholdChanged(Entity<LightColorOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
//     {
//         var percentage = ;
//         var hsvNormal = Color.ToHsv(ent.Comp.LightColorNormal);
//         var hsvDelam = Color.ToHsv(ent.Comp.LightColorDelam);
//         var hsvFinal = Vector4.Lerp(hsvDelam, hsvNormal, integrity / 100f);

//         Light.SetEnergy(ent, 2f * scalar, light);
//         Light.SetRadius(ent, 10f * scalar, light);
//         Light.SetColor(ent, Color.FromHsv(hsvFinal), light);
//     }
// }
