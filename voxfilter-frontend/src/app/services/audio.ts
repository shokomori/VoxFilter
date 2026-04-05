import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class Audio {
  private readonly api = 'http://localhost:5000/api/audio';

  constructor(private readonly http: HttpClient) {}

  upload(file: File) {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<{ jobId: string }>(`${this.api}/upload`, form);
  }

  process(jobId: string) {
    return this.http.post<{ status: string }>(`${this.api}/process`, { jobId });
  }

  getResult(jobId: string) {
    return `${this.api}/result/${jobId}`;
  }
}
