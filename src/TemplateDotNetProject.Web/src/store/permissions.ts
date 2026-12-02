import { create } from "zustand";
import { authApi } from "../features/auth/api/authApi";

interface PermissionsState {
    permissions: string[];
    loading: boolean;
    loaded: boolean;
    load: (force?: boolean) => Promise<void>;
    clear: () => void;
    has: (permission: string) => boolean;
}

export const usePermissionsStore = create<PermissionsState>((set, get) => ({
    permissions: [],
    loading: false,
    loaded: false,

    async load(force = false) {
        if (get().loading || (get().loaded && !force)) {
            return;
        }

        set({ loading: true });

        try {
            const permissions = await authApi.getPermissions();
            set({ permissions, loading: false, loaded: true });
        } catch {
            set({ loading: false, loaded: true });
        }
    },

    clear: () => set({ permissions: [], loading: false, loaded: false }),

    has: (permission) => get().permissions.includes(permission),
}));
