import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Audio } from '../../services/audio';

@Component({
  selector: 'app-result',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './result.html',
  styleUrl: './result.css',
})
export class Result {
  originalUrl = '';
  cleanedUrl = '';

  constructor(
    private readonly route: ActivatedRoute,
    private readonly audio: Audio,
  ) {
    const id = this.route.snapshot.queryParams['id'] ?? '';
    this.cleanedUrl = id ? this.audio.getResult(id) : '';
    this.originalUrl = sessionStorage.getItem('voxfilter-original-url') ?? '';
  }

}
