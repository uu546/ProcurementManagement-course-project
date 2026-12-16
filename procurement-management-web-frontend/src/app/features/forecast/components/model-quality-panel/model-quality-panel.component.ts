import { Component, input, output } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { BacktestOutput } from '../../models/backtest-output';

@Component({
  imports: [DecimalPipe],
  selector: 'app-model-quality-panel',
  styleUrl: './model-quality-panel.component.scss',
  templateUrl: './model-quality-panel.component.html',
})
export class ModelQualityPanelComponent {
  readonly backtest = input<BacktestOutput | null>(null);
  readonly loading = input(false);
  readonly error = input<string | null>(null);
  readonly run = output<void>();

  protected onRun(): void {
    this.run.emit();
  }
}
