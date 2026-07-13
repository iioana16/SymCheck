export interface RegisterDTO {
  name: string;
  email: string;
  password: string;
}

export interface LoginDTO {
  email: string;
  password: string;
}

export interface GoogleLoginDTO {
  idToken: string;
}

export interface AuthResponseDTO {
  id: string;
  email: string;
  displayName: string;
  token: string;
}

export interface ErrorResponse {
  error: string;
  status: number;
}
