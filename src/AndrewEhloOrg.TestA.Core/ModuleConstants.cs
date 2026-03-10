using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace AndrewEhloOrg.TestA.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-a:access";
            public const string Create = "test-a:create";
            public const string Read = "test-a:read";
            public const string Update = "test-a:update";
            public const string Delete = "test-a:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestAEnabled { get; } = new()
            {
                Name = "TestA.Enabled",
                GroupName = "TestA|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestAEnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
