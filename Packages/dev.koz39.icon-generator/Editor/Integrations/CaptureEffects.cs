using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KOZ39.IconGenerator
{
    internal interface ICaptureEffects
    {
        void Apply(
            Renderer original,
            Renderer copy,
            bool skipShapeDeletion,
            ICollection<Mesh> ownedMeshes,
            ICollection<CaptureValidationException> warnings
        );
    }

    internal sealed class CaptureEffectsCache
    {
        private readonly Dictionary<
            string,
            (ICaptureEffects Effects, CaptureValidationException Warning)
        > _entries = new();

        internal ICaptureEffects Get(
            ResolvedCaptureSelection selection,
            IReadOnlyCollection<Component> forcedMenuItems,
            out CaptureValidationException warning
        )
        {
            static string Ids(IEnumerable<Object> items) =>
                string.Join(",", items.Select(item => item.GetInstanceID()).OrderBy(id => id));
            var key = string.Join(
                "|",
                new IEnumerable<Object>[]
                {
                    selection.Sources,
                    selection.Excluded,
                    selection.EnabledInactiveObjects,
                    forcedMenuItems ?? Array.Empty<Component>(),
                }.Select(Ids)
            );

            if (!_entries.TryGetValue(key, out var entry))
            {
                var effects = NdmfCaptureBridge.Create(selection, forcedMenuItems, out var created);
                entry = (effects, created);
                _entries.Add(key, entry);
            }

            warning = entry.Warning;

            return entry.Effects;
        }
    }
}
