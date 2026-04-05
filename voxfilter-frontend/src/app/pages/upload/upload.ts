import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Audio } from '../../services/audio';

@Component({
  selector: 'app-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './upload.html',
  styleUrl: './upload.css',
})
export class Upload {
  selectedFile: File | null = null;

  constructor(
    private readonly audioService: Audio,
    private readonly router: Router,
  ) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.selectedFile = input.files[0];
    }
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    const file = event.dataTransfer?.files[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  upload(): void {
    if (!this.selectedFile) {
      return;
    }

    const originalUrl = URL.createObjectURL(this.selectedFile);
    sessionStorage.setItem('voxfilter-original-url', originalUrl);

    this.audioService.upload(this.selectedFile).subscribe({
      next: (res) => {
        this.router.navigate(['/processing'], { queryParams: { id: res.jobId } });
      },
      error: () => {
        alert('Upload failed. Please make sure the API is running.');
      },
    });
  }
}
