import { Component, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProductOutput } from '../../../catalog/models/product-output';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-forecast-controls',
  styleUrl: './forecast-controls.component.scss',
  templateUrl: './forecast-controls.component.html',
})
export class ForecastControlsComponent {
  readonly departmentName = input('');
  readonly products = input<ProductOutput[]>([]);
  readonly selectedProductId = input<number | null>(null);
  readonly loading = input(false);
  readonly productChange = output<number | null>();
  readonly submitted = output<void>();

  readonly form = new FormGroup({
    productId: new FormControl<number | null>(null, { validators: [Validators.required] }),
  });

  constructor() {
    effect(() => {
      this.form.controls.productId.setValue(this.selectedProductId(), { emitEvent: false });
    });
  }

  protected onProductChange(): void {
    this.productChange.emit(this.form.controls.productId.value);
  }

  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.submitted.emit();
  }
}
