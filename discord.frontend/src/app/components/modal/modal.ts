import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './modal.html',
  styleUrl: './modal.scss',
})
export class Modal {
  @Input() open = false;
  @Input() title = '';
  @Input() subtitle = '';
  @Input() backdropClosable = true;

  @Output() closed = new EventEmitter<void>();

  onBackdropClick() {
    if (!this.backdropClosable) return;
    this.closed.emit();
  }
}

