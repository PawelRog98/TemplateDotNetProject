export interface ApiEnvelope<T> {
    data: T;
    success: boolean;
    message: string;
    errors?: string[];
    metaData?: unknown;
}

export interface ApiErrorBody {
    success?: boolean;
    message?: string;
    errors?: string[];
}
