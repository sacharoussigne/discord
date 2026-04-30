import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-icon',
  standalone: true,
  templateUrl: './icon.html',
  styleUrl: './icon.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Icon {
  @Input({ required: true }) name!: string;
  @Input() size: number | string = 20;
  @Input() ariaLabel: string | null = null;
  @Input() decorative = true;

  get computedAriaHidden(): 'true' | null {
    return this.decorative ? 'true' : null;
  }

  get computedAriaLabel(): string | null {
    if (this.decorative) return null;
    return this.ariaLabel ?? this.name;
  }
}

