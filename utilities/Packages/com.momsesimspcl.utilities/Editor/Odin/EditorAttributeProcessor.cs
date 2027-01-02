using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector.Editor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Odin.Editor
{
    /// <summary>
    /// Hands Odin Unity's own attribute for each <see cref="EditorTooltipAttribute"/> and <see cref="EditorHeaderAttribute"/>. <br/>
    /// <i>Without it Odin shows no <see cref="EditorTooltipAttribute"/> and draws the header without Unity's style.</i>
    /// </summary>
    public sealed class EditorAttributeProcessor : OdinAttributeProcessor
    {
        #region Methods
        /// <summary>
        /// Replaces the attributes of one member.
        /// </summary>
        /// <param name="_ParentProperty">The property that holds the member.</param>
        /// <param name="_Member">The member.</param>
        /// <param name="_Attributes">The attributes Odin uses for the member.</param>
        public override void ProcessChildMemberAttributes(InspectorProperty _ParentProperty, MemberInfo _Member, List<Attribute> _Attributes)
        {
            for (var i = 0; i < _Attributes.Count; i++)
            {
                _Attributes[i] = _Attributes[i] switch
                {
                    EditorTooltipAttribute _tooltip => new TooltipAttribute(_tooltip.tooltip) { order = _tooltip.order },
                    EditorHeaderAttribute _header => new HeaderAttribute(_header.header) { order = _header.order },
                    _ => _Attributes[i]
                };
            }
        }
        #endregion
    }
}
