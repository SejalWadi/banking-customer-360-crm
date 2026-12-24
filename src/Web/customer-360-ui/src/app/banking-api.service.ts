import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

export interface Customer {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  segment: string;
  kycStatus: string;
  relationshipHealthScore: number;
}

export interface Account {
  id: string;
  customerId: string;
  accountNumber: string;
  accountType: string | number;
  balance: number;
  status: string | number;
}

export interface Transaction {
  id: string;
  accountId: string;
  type: string | number;
  amount: number;
  balanceAfter: number;
  timestamp: string;
  description?: string;
  referenceId: string;
}

export interface Complaint {
  id: string;
  ticketNumber: string;
  category: string;
  subject: string;
  description: string;
  priority: string | number;
  status: string | number;
  assignedTo?: string;
  slaDueAt: string;
  escalatedAt?: string;
  createdAt: string;
}

export interface ServiceRequest {
  id: string;
  requestNumber: string;
  customerId: string;
  accountId?: string;
  requestType: string | number;
  status: string | number;
  requestedBy: string;
  approvedBy?: string;
  approvalNotes?: string;
  createdAt: string;
  updatedAt: string;
}

export interface Communication {
  id: string;
  customerId: string;
  channel: string | number;
  direction: string | number;
  subject: string;
  summary: string;
  referenceId?: string;
  occurredAt: string;
}

@Injectable({ providedIn: 'root' })
export class BankingApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.gatewayUrl;

  getCustomers(query = ''): Observable<Customer[]> {
    let params = new HttpParams();
    if (query.trim()) params = params.set('q', query.trim());
    return this.http.get<Customer[]>(`${this.baseUrl}/api/customers`, { params });
  }

  getCustomer(id: string): Observable<Customer> {
    return this.http.get<Customer>(`${this.baseUrl}/api/customers/${id}`);
  }

  getAccounts(customerId: string): Observable<Account[]> {
    return this.http.get<Account[]>(`${this.baseUrl}/api/accounts`, { params: { customerId } });
  }

  getTransactions(accountId: string): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(`${this.baseUrl}/api/accounts/${accountId}/transactions`);
  }

  getComplaints(customerId: string): Observable<Complaint[]> {
    return this.http.get<Complaint[]>(`${this.baseUrl}/api/complaints`, { params: { customerId } });
  }

  getServiceRequests(customerId: string): Observable<ServiceRequest[]> {
    return this.http.get<ServiceRequest[]>(`${this.baseUrl}/api/service-requests`, { params: { customerId } });
  }

  getCommunications(customerId: string): Observable<Communication[]> {
    return this.http.get<Communication[]>(`${this.baseUrl}/api/communications`, { params: { customerId } });
  }

  decideServiceRequest(id: string, decision: 'approve' | 'reject'): Observable<ServiceRequest> {
    return this.http.post<ServiceRequest>(`${this.baseUrl}/api/service-requests/${id}/${decision}`, {});
  }
}
