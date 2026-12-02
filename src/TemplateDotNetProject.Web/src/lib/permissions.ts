/**
 * Permission codes shared with the backend. The backend is the source of truth;
 * keep these values in sync with Domain/Permissions/Permissions.cs.
 */
export const Permissions = {
    Users: {
        View: "users.view",
        Manage: "users.manage",
    },
} as const;
