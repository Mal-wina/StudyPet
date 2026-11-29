export interface User {
    sub: string;
    email: string;
    nameId: string;
    jti: string;
    iat: number;
    exp: number;
    iss: string;
    aud: string;
    role?: string;
}