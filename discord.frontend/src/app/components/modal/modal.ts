import { CommonModule } from '@angular/common';
import { Component, EventEmitter, HostListener, Input, Output } from '@angular/core';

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

  @HostListener('document:keydown.escape')
  onEscapeKeydown() {
    if (!this.open) return;
    this.closed.emit();
  }

  onBackdropClick() {
    if (!this.backdropClosable) return;
    this.closed.emit();
  }
}

