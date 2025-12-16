export interface ProfileInfo {
  sub: string;
  name: string;
  email: string;
  roles?: string[];
}

export interface Token {
  token: string;
}