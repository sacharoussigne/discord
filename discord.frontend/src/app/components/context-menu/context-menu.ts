import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, HostListener } from '@angular/core';

export interface ContextMenuItem {
  label: string;
  action: () => void;
  disabled?: boolean;
  variant?: 'default' | 'danger';
}

@Component({
  selector: 'app-context-menu',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './context-menu.html',
  styleUrl: './context-menu.scss',
})
export class ContextMenu {
  @Input() open = false;
  @Input() x = 0;
  @Input() y = 0;
  @Input() items: ContextMenuItem[] = [];

  @Output() closed = new EventEmitter<void>();

  get adjustedX(): number {
    if (typeof window === 'undefined') return this.x;
    const menuWidth = 200;
    const padding = 8;
    if (this.x + menuWidth > window.innerWidth - padding) {
      return window.innerWidth - menuWidth - padding;
    }
    return this.x;
  }

  get adjustedY(): number {
    if (typeof window === 'undefined') return this.y;
    const itemHeight = 36;
    const menuHeight = this.items.length * itemHeight + 8;
    const padding = 8;
    if (this.y + menuHeight > window.innerHeight - padding) {
      return window.innerHeight - menuHeight - padding;
    }
    return this.y;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (this.open) {
      const target = event.target as HTMLElement;
      if (!target.closest('.contextMenu')) {
        this.close();
      }
    }
  }

  @HostListener('document:contextmenu', ['$event'])
  onDocumentContextMenu(event: MouseEvent) {
    if (this.open) {
      event.preventDefault();
      const target = event.target as HTMLElement;
      if (!target.closest('.contextMenu')) {
        this.close();
      }
    }
  }

  @HostListener('window:resize')
  onWindowResize() {
    if (this.open) {
      this.close();
    }
  }

  close() {
    this.open = false;
    this.closed.emit();
  }

  handleItemClick(item: ContextMenuItem, event: Event) {
    event.stopPropagation();
    if (item.disabled) {
      return;
    }
    item.action();
    this.close();
  }
}
