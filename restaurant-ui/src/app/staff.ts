import { Component, computed, inject, signal } from '@angular/core';
import { StaffMember, StaffService, TableGroup } from './staff.service';

@Component({
  selector: 'app-staff',
  templateUrl: './staff.html'
})
export class Staff {
  private staffService = inject(StaffService);

  staff = signal<StaffMember[]>([]);
  tables = signal<TableGroup[]>([]);
  approved = computed(() => this.staff().filter(s => !s.isPending));
  error = signal('');

  constructor() {
    this.load();
    this.loadTables();
  }

  loadTables() {
    this.staffService.getTables().subscribe({
      next: list => this.tables.set(list),
      error: () => this.error.set('Could not load the tables.')
    });
  }

  assign(group: TableGroup, value: string) {
    const staffId = value ? Number(value) : null;

    this.staffService.assignTables(group.firstTable, staffId).subscribe({
      next: () => this.loadTables(),
      error: () => {
        this.error.set('Could not assign these tables.');
        this.loadTables();
      }
    });
  }

  load() {
    this.staffService.getAll().subscribe({
      next: list => this.staff.set(list),
      error: () => this.error.set('Could not load the staff list.')
    });
  }

  approve(member: StaffMember) {
    this.staffService.approve(member.id).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not approve this account.')
    });
  }

  reject(member: StaffMember) {
    if (!confirm(`Reject and delete ${member.username}?`)) return;

    this.staffService.reject(member.id).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not reject this account.')
    });
  }
}
