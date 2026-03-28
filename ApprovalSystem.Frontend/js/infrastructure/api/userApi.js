export class UserApi {
  constructor(baseUrl) {
    this.baseUrl = baseUrl;
  }

  // === MÉTODOS PRIVADOS ===

  _getHeaders() {
    const userJson = sessionStorage.getItem('user');
    const user = userJson ? JSON.parse(userJson) : null;

    const headers = {
      'Content-Type': 'application/json'
    };

    if (user && user.token) {
      headers['Authorization'] = `Bearer ${user.token}`;
    }
    return headers;
  }

  async _processResponse(response) {
    if (!response.ok) {
      const text = await response.text();
      try {
        const jsonError = JSON.parse(text);
        throw new Error(jsonError.message || jsonError.error || text);
      } catch (e) {
        throw new Error(`Error API (${response.status}): ${text}`);
      }
    }
    if (response.status === 204) return null;
    const text = await response.text();
    return text ? JSON.parse(text) : null;
  }

  // === ENDPOINTS ===

  async getAll() {
    const response = await fetch(`${this.baseUrl}/Metadata/Users`, {
      method: 'GET',
      headers: this._getHeaders()
    });
    return await this._processResponse(response) || [];
  }
}