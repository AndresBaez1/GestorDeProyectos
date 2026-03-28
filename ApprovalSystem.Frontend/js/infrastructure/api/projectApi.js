export class ProjectApi {
  constructor(baseUrl) {
    this.baseUrl = baseUrl;
  }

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

  async getProjects(creatorId = null) {
    const queryParams = creatorId ? `?creatorId=${creatorId}` : '';
    const url = `${this.baseUrl}/Projects${queryParams}`;

    const response = await fetch(url, {
      method: 'GET',
      headers: this._getHeaders()
    });
    return await this._processResponse(response) || [];
  }

  async getById(id) {
    const response = await fetch(`${this.baseUrl}/Projects/${id}`, {
      method: 'GET',
      headers: this._getHeaders()
    });
    return await this._processResponse(response);
  }

  async create(projectData) {
    const payload = {
      title: projectData.Title,
      description: projectData.Description,
      estimatedAmount: parseFloat(projectData.EstimatedAmount),
      estimatedDuration: parseInt(projectData.EstimatedDuration),
      area: parseInt(projectData.AreaId),
      type: parseInt(projectData.TypeId),
      user: parseInt(projectData.CreatorId)
    };

    const response = await fetch(`${this.baseUrl}/Projects`, {
      method: 'POST',
      headers: this._getHeaders(),
      body: JSON.stringify(payload)
    });
    return await this._processResponse(response);
  }

  async update(id, data) {
    const response = await fetch(`${this.baseUrl}/Projects/${id}`, {
      method: 'PUT',
      headers: this._getHeaders(),
      body: JSON.stringify(data)
    });
    if (response.ok) return true;
    await this._processResponse(response);
  }

  async approveStep(projectId, stepOrder, statusId, approverId, comments) {
    const payload = {
      status: parseInt(statusId),
      user: parseInt(approverId),
      stepOrder: parseInt(stepOrder),
      observation: comments || ""
    };

    const url = `${this.baseUrl}/Projects/${projectId}/decision`;

    const response = await fetch(url, {
      method: 'POST',
      headers: this._getHeaders(),
      body: JSON.stringify(payload)
    });
    return await this._processResponse(response);
  }

  async getAreas() {
    const response = await fetch(`${this.baseUrl}/Metadata/Areas`, {
      method: 'GET',
      headers: this._getHeaders()
    });
    return await this._processResponse(response) || [];
  }

  async getProjectTypes() {
    const response = await fetch(`${this.baseUrl}/Metadata/ProjectTypes`, {
      method: 'GET',
      headers: this._getHeaders()
    });
    return await this._processResponse(response) || [];
  }
}
