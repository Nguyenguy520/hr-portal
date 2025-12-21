import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private pending = 0;
  private showTimer: any = null;
  isLoading = signal(false);

  // Small delay to avoid flashing the spinner for very fast requests
  private readonly showDelayMs = 150;

  start(): void {
    this.pending++;
    if (this.pending === 1) {
      // first pending -> schedule show
      if (this.showTimer) clearTimeout(this.showTimer);
      this.showTimer = setTimeout(() => {
        if (this.pending > 0) this.isLoading.set(true);
      }, this.showDelayMs);
    }
  }

  stop(): void {
    this.pending = Math.max(0, this.pending - 1);
    if (this.pending === 0) {
      if (this.showTimer) {
        clearTimeout(this.showTimer);
        this.showTimer = null;
      }
      if (this.isLoading()) this.isLoading.set(false);
    }
  }

  reset(): void {
    this.pending = 0;
    if (this.showTimer) {
      clearTimeout(this.showTimer);
      this.showTimer = null;
    }
    this.isLoading.set(false);
  }
}
