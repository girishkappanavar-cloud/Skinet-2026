import { Component, inject, signal } from '@angular/core';
import { ProductItem } from './product-item/product-item';
import { MatDialog } from '@angular/material/dialog';
import { FiltersDialog } from './filters-dialog/filters-dialog';
import { MatIcon } from '@angular/material/icon';
import { MatButton, MatIconButton } from '@angular/material/button';
import { MatMenuTrigger, MatMenu } from '@angular/material/menu';

import { MatListOption, MatSelectionList, MatSelectionListChange } from '@angular/material/list';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { form, FormField } from '@angular/forms/signals';
import { ShopService } from '../../core/services/shop.service';

@Component({
  imports: [
    ProductItem,
    MatIcon,
    MatButton,
    MatMenuTrigger,
    MatListOption,
    MatMenu,
    MatSelectionList,
    MatPaginator,

    FormField,
    MatIconButton,
  ],
  selector: 'app-shop',
  styleUrl: './shop.css',
  templateUrl: './shop.html',
})
export class Shop {
  protected shopService = inject(ShopService);
  private dialogService = inject(MatDialog);
  protected SortOptions = [
    { name: 'Alphabetical', value: 'name' },
    { name: 'Price: Low-High', value: 'priceAsc' },
    { name: 'Price:High-Low', value: 'priceDesc' },
  ];

  protected pageSizeOptions = [5, 10, 15, 20];

  private searchModel = signal({
    searchTerm: '',
  });
  protected searchForm = form(this.searchModel);

  onReset() {
    this.shopService.shopParams.set({
      brands: [],
      types: [], // intialised    empty arrar
      sort: 'name',
      pageNumber: 1,
      pageSize: 10,
      search: '', // empty string
    });

    // reset the search bar content also after refersh
    if (this.searchForm.searchTerm().value() !== '') this.searchForm.searchTerm().value.set('');
  }

  OnSearchChange(event: Event) {
    event.preventDefault();
    this.shopService.shopParams.update((current) => ({
      ...current,
      pageNumber: 1,
      search: this.searchForm.searchTerm().value(),
    }));
  }

  onPaginationEvent(event: PageEvent) {
    this.shopService.shopParams.update((current) => ({
      ...current,
      pageNumber: event.pageIndex + 1,
      pageSize: event.pageSize,
    }));
  }

  onSortChange(event: MatSelectionListChange) {
    const selectedOption = event.options[0];
    if (selectedOption) {
      this.shopService.shopParams.update((current) => ({
        ...current,
        pageNumber: 1,
        sort: selectedOption.value,
      }));
    }
  }

  openFiltersDialog() {
    const dialogRef = this.dialogService.open(FiltersDialog, {
      width: '500px',
      height: '500px',
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.shopService.shopParams.update((current) => ({
          ...current,
          pageNumber: 1,
          brands: result.selectedBrands,
          types: result.selectedTypes,
        }));
      }
    });
  }
}
