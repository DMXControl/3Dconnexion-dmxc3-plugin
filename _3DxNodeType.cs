using Lumos.GUI.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using System;
using System.Linq;

namespace Lumos3DconnexionPlugin
{
    /// <summary>
    /// The node type of the 3D mouse: one element for the device with an output per axis
    /// </summary>
    internal static class _3DxNodeType
    {
        public const string TYPE_ID = "Device";
        public const string ELEMENT_ID = "Device";

        /// <summary>
        /// The ID of the sources of older projects, followed by "-" and the axis
        /// </summary>
        private const string LEGACY_SOURCE_ID = "{274CBFD7-8BE9-4636-8DD2-17EA001FA78C}";

        public const double MIN_VALUE = 0;
        public const double MAX_VALUE = 100;

        public static PluginNodeTypeBuilder CreateBuilder(GuiPluginBase plugin)
        {
            var builder = PluginNodeTypeBuilder.Create(plugin, TYPE_ID, _3DxPlugin.PLUGIN_NAME)
                .WithCategory(_3DxPlugin.PLUGIN_NAME)
                .WithDescription("The six axes of the 3D mouse: moving and rotating along X, Y and Z");

            var axes = Enum.GetValues(typeof(E3DxAchsis)).Cast<E3DxAchsis>().ToList();
            foreach (var axis in axes)
                builder.AddOutput(GetPortID(axis), GetPortName(axis), EWellKnownInputType.Numeric, MIN_VALUE, MAX_VALUE);
            foreach (var axis in axes)
                builder.AddLegacyMapping(LEGACY_SOURCE_ID + "-" + axis, false, ELEMENT_ID, GetPortID(axis));

            return builder;
        }

        public static PluginNodeElement CreateElement() => new PluginNodeElement(ELEMENT_ID, _3DxPlugin.PLUGIN_NAME);

        /// <summary>
        /// Never changes, so the connections of the port are kept
        /// </summary>
        public static string GetPortID(E3DxAchsis axis) => axis.ToString();

        private static string GetPortName(E3DxAchsis axis)
        {
            switch (axis)
            {
                case E3DxAchsis.TX: return "Move X";
                case E3DxAchsis.TY: return "Move Y";
                case E3DxAchsis.TZ: return "Move Z";
                case E3DxAchsis.RX: return "Rotate X";
                case E3DxAchsis.RY: return "Rotate Y";
                case E3DxAchsis.RZ: return "Rotate Z";
                default: return axis.ToString();
            }
        }
    }
}
