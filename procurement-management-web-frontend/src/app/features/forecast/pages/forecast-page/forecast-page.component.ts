import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { AuthService } from '../../../../core/auth/auth.service';
import { DepartmentService } from '../../../catalog/services/department.service';
import { ProductService } from '../../../catalog/services/product.service';
import { ForecastControlsComponent } from '../../components/forecast-controls/forecast-controls.component';
import { ForecastHistoryTableComponent } from '../../components/forecast-history-table/forecast-history-table.component';
import { ForecastResultComponent } from '../../components/forecast-result/forecast-result.component';
import { ModelQualityPanelComponent } from '../../components/model-quality-panel/model-quality-panel.component';
import { ForecastService } from '../../services/forecast.service';

@Component({
  imports: [
    ForecastControlsComponent,
    ForecastResultComponent,
    ForecastHistoryTableComponent,
    ModelQualityPanelComponent,
  ],
  selector: 'app-forecast-page',
  styleUrl: './forecast-page.component.scss',
  templateUrl: './forecast-page.component.html',
})
export class ForecastPageComponent {
  private readonly forecastService = inject(ForecastService);
  private readonly productService = inject(ProductService);
  private readonly departmentService = inject(DepartmentService);
  private readonly auth = inject(AuthService);

  protected readonly forecast = toSignal(this.forecastService.forecast$, { initialValue: null });
  protected readonly loading = toSignal(this.forecastService.loading$, { initialValue: false });
  protected readonly error = toSignal(this.forecastService.error$, { initialValue: null });
  protected readonly insufficient = toSignal(this.forecastService.insufficient$, { initialValue: false });
  protected readonly backtest = toSignal(this.forecastService.backtest$, { initialValue: null });
  protected readonly backtestLoading = toSignal(this.forecastService.backtestLoading$, { initialValue: false });
  protected readonly backtestError = toSignal(this.forecastService.backtestError$, { initialValue: null });
  protected readonly products = toSignal(this.productService.products$, { initialValue: [] });
  protected readonly catalogError = toSignal(this.productService.error$, { initialValue: null });
  private readonly departments = toSignal(this.departmentService.departments$, { initialValue: [] });
  private readonly session = toSignal(this.auth.session$, { initialValue: this.auth.getSession() });
  protected readonly selectedProductId = signal<number | null>(null);
  protected readonly departmentName = computed(() => {
    const departmentId = this.session()?.departmentId;
    const department = this.departments().find((item) => item.id === departmentId);
    return department?.name ?? this.forecast()?.departmentName ?? `Id ${departmentId ?? ''}`;
  });
  protected readonly canSeeQuality = computed(() => this.session()?.roles.includes('DepartmentManager') ?? false);

  constructor() {
    // this.selectedProductId.set(2);
    // this.onRecalculate();
    this.productService.loadProducts();
    this.departmentService.loadDepartments();
  }

  protected onProductChange(productId: number | null): void {
    this.selectedProductId.set(productId);
    if (productId === null) {
      this.forecastService.clearForecast();
      return;
    }
    this.forecastService.loadForecast(productId);
  }

  protected onRecalculate(): void {
    const productId = this.selectedProductId();
    if (productId !== null) this.forecastService.loadForecast(productId);
  }

  protected onRunBacktest(): void {
    this.forecastService.loadBacktest();
  }
}
