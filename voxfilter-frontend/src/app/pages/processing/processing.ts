import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Audio } from '../../services/audio';

@Component({
  selector: 'app-processing',
  standalone: true,
  imports: [],
  templateUrl: './processing.html',
  styleUrl: './processing.css',
})
export class Processing implements OnInit {
  constructor(
    private readonly route: ActivatedRoute,
    private readonly audio: Audio,
    private readonly router: Router,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.queryParams['id'];
    if (!id) {
      this.router.navigate(['/upload']);
      return;
    }

    this.audio.process(id).subscribe({
      next: () => {
        this.router.navigate(['/result'], { queryParams: { id } });
      },
      error: () => {
        alert('Processing failed. Make sure ffmpeg is installed and API is running.');
        this.router.navigate(['/upload']);
      },
    });
  }
}
