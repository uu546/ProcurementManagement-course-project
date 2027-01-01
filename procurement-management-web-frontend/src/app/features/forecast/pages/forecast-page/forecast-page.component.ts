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
import { Observable } from 'rxjs';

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
  private readonly _forecastService = inject(ForecastService);
  private readonly _productService = inject(ProductService);
  private readonly _departmentService = inject(DepartmentService);
  private readonly _auth = inject(AuthService);

  protected readonly forecast = toSignal(this._forecastService.forecast$, { initialValue: null });
  protected readonly loading = toSignal(this._forecastService.loading$, { initialValue: false });
  protected readonly error = toSignal(this._forecastService.error$, { initialValue: null });
  protected readonly insufficient = toSignal(this._forecastService.insufficient$, { initialValue: false });
  protected readonly backtest = toSignal(this._forecastService.backtest$, { initialValue: null });
  protected readonly backtestLoading = toSignal(this._forecastService.backtestLoading$, { initialValue: false });
  protected readonly backtestError = toSignal(this._forecastService.backtestError$, { initialValue: null });
  protected readonly products = toSignal(this._productService.products$, { initialValue: [] });
  protected readonly catalogError = toSignal(this._productService.error$, { initialValue: null });
  private readonly _departments$ = toSignal(this._departmentService.departments$, { initialValue: [] });
  private readonly _session$ = toSignal(this._auth.session$, { initialValue: this._auth.getSession() });
  protected readonly selectedProductId = signal<number | null>(null);
  protected readonly departmentName = computed(() => {
    const departmentId = this._session$()?.departmentId;
    const department = this._departments$().find((item) => item.id === departmentId);
    return department?.name ?? this.forecast()?.departmentName ?? `Id ${departmentId ?? ''}`;
  });
  protected readonly canSeeQuality = computed(() => this._session$()?.roles.includes('DepartmentManager') ?? false);

  constructor() {
    // this.selectedProductId.set(2);
    // this.onRecalculate();
    this._productService.loadProducts();
    this._departmentService.loadDepartments();
  }

  protected onProductChange(productId: number | null): void {
    this.selectedProductId.set(productId);
    if (productId === null) {
      this._forecastService.clearForecast();
      return;
    }
    this._forecastService.loadForecast(productId);
  }

  protected onRecalculate(): void {
    const productId = this.selectedProductId();
    if (productId !== null) this._forecastService.loadForecast(productId);
  }

  protected onRunBacktest(): void {
    this._forecastService.loadBacktest();
  }
}
