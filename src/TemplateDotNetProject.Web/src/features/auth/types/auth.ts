export interface AuthTokenDto {
    accessToken: string;
    refreshToken: string;
    accessTokenExpiresAtUtc: string;
    userNick: string;
    userId: string;
}

export interface UserProfile {
    userId: string;
    email: string;
    publicNick: string;
    firstName: string;
    lastName: string;
    isEmailConfirmed: boolean;
    roleName: string;
    createdAtUtc: string;
}

export interface UserPermissions {
    permissions: string[];
}

export interface RegisterPayload {
    email: string;
    password: string;
    confirmPassword: string;
    publicNick: string;
    firstName: string;
    lastName: string;
}

export interface LoginPayload {
    email: string;
    password: string;
}

export interface RegisterResult {
    userId: string;
}

export interface UpdateProfilePayload {
    publicNick: string;
    firstName: string;
    lastName: string;
}
