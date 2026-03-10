namespace AndrewEhloOrg.TestC.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Create = "test-c:create";
            public const string Read = "test-c:read";
            public const string Update = "test-c:update";
            public const string Delete = "test-c:delete";

            public static string[] AllPermissions { get; } =
            [
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }
}
