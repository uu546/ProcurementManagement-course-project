export interface JwtPayload {
  [key: string]: unknown;
  sub?: string;
  exp?: number;
  email?: string;
  role?: string | string[];
  department_id?: string;
  department_name?: string;
  first_name?: string;
  last_name?: string;
  user_full_name?: string;
}

const CLAIM_ALIASES: Record<string, string> = {
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier': 'sub',
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress': 'email',
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': 'role',
};

/**
 * Метод заменяет длинные claim'ы ASP.NET Core на короткие имена JWT.
 * @param payload Разобранный payload токена.
 * @returns Payload с каноническими именами claim'ов.
 */
function normalizeClaims(payload: Record<string, unknown>): JwtPayload {
  for (const [uri, alias] of Object.entries(CLAIM_ALIASES)) {
    if (payload[uri] === undefined) {
      continue;
    }

    if (payload[alias] === undefined) {
      payload[alias] = payload[uri];
    }

    delete payload[uri];
  }

  return payload as JwtPayload;
}

export function decodeJwt(token: string): JwtPayload | null {
  try {
    const payload = token.split('.')[1];
    const json = decodeURIComponent(
      atob(payload.replace(/-/g, '+').replace(/_/g, '/'))
        .split('')
        .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join(''),
    );

    return normalizeClaims(JSON.parse(json) as Record<string, unknown>);
  } catch {
    return null;
  }
}
