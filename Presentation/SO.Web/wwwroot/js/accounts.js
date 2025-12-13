// Accounts Management System
class AccountsManager {
    constructor() {
        this.baseUrl = '/Accounts';
        this.currentPage = 1;
        this.pageSize = 10;
        this.totalCount = 0;
        this.filteredData = [];
        this.initializeEventListeners();
        this.initializeFilters();
    }

    initializeEventListeners() {
        // Load accounts on page load
        if ($('#accountsTable').length) {
            this.loadAccounts();
        }

        // Search functionality
        $('#searchInput').on('input', this.debounce(() => this.applyFilters(), 300));
        $('#searchBtn').on('click', () => this.applyFilters());
        
        // Filter changes
        $('#statusFilter, #sortBy').on('change', () => this.applyFilters());
        
        // Clear filters
        $('#clearFilters').on('click', () => this.clearFilters());
        
        // Refresh button
        $('#refreshBtn').on('click', () => this.loadAccounts());
        
        // Export button
        $('#exportClientsBtn').on('click', () => this.exportClients());
        
        // Pagination
        $('#prevPage').on('click', () => this.previousPage());
        $('#nextPage').on('click', () => this.nextPage());

        // Create account form
        $('#createAccountForm').on('submit', (e) => this.createAccount(e));

        // Edit account form
        $('#editAccountForm').on('submit', (e) => this.updateAccount(e));

        // View details buttons - Click anywhere on button (icon or button itself)
        $(document).on('click', '.view-account-btn', (e) => {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            // Always get the button element, even if icon was clicked
            const $btn = $(e.currentTarget);
            const id = $btn.data('id') || $btn.attr('data-id');
            
            console.log('View button clicked, ID:', id, 'Target:', e.target, 'CurrentTarget:', e.currentTarget);
            
            if (id && id !== 'undefined') {
                this.viewAccountDetails(id);
            } else {
                console.error('No valid ID found on view button');
                this.showAlert('Invalid account ID', 'danger');
            }
        });

        // Edit buttons - Click anywhere on button (icon or button itself)
        $(document).on('click', '.edit-account-btn', (e) => {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            // Always get the button element, even if icon was clicked
            const $btn = $(e.currentTarget);
            const id = $btn.data('id') || $btn.attr('data-id');
            
            console.log('Edit button clicked, ID:', id, 'Target:', e.target, 'CurrentTarget:', e.currentTarget);
            
            if (id && id !== 'undefined') {
                this.editAccount(id);
            } else {
                console.error('No valid ID found on edit button');
                this.showAlert('Invalid account ID', 'danger');
            }
        });

        // Delete buttons - Click anywhere on button (icon or button itself)
        $(document).on('click', '.delete-account-btn', (e) => {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            // Always get the button element, even if icon was clicked
            const $btn = $(e.currentTarget);
            const id = $btn.data('id') || $btn.attr('data-id');
            
            console.log('Delete button clicked, ID:', id, 'Target:', e.target, 'CurrentTarget:', e.currentTarget);
            
            if (id && id !== 'undefined') {
                this.showDeleteConfirmation(id);
            } else {
                console.error('No valid ID found on delete button');
                this.showAlert('Invalid account ID', 'danger');
            }
        });

        // Edit from details modal
        $('#editFromDetails').on('click', () => {
            const id = $('#accountDetailsModal').data('account-id');
            if (id) {
                this.editAccount(id);
            }
        });

        // Contact persons button
        $(document).on('click', '.contact-persons-btn', (e) => {
            e.preventDefault();
            e.stopPropagation();
            const $btn = $(e.currentTarget);
            const id = $btn.data('id') || $btn.attr('data-id');
            if (id && id !== 'undefined') {
                this.showContactPersons(id);
            }
        });

        // Contact person forms
        $('#createContactPersonForm').on('submit', (e) => this.createContactPerson(e));
        $('#editContactPersonForm').on('submit', (e) => this.updateContactPerson(e));
        
        // Contact person edit/delete buttons
        $(document).on('click', '.edit-contact-person-btn', (e) => {
            e.preventDefault();
            const id = $(e.currentTarget).data('id');
            if (id) this.editContactPerson(id);
        });
        
        $(document).on('click', '.delete-contact-person-btn', (e) => {
            e.preventDefault();
            const id = $(e.currentTarget).data('id');
            if (id) this.deleteContactPerson(id);
        });

        // Open create contact person modal
        $('#addContactPersonBtn').on('click', () => {
            let accountId = $('#contactPersonsModal').data('account-id');
            // Fallback to window variable if data attribute is not available
            if (!accountId && window.currentAccountId) {
                accountId = window.currentAccountId;
            }
            console.log('Add contact person button clicked, accountId:', accountId);
            if (accountId) {
                $('#createContactPersonModal').modal('show');
            } else {
                console.error('AccountId not found when clicking add button!');
            }
        });

        // Load addresses when create contact person modal is shown
        $('#createContactPersonModal').on('shown.bs.modal', async () => {
            let accountId = $('#contactPersonsModal').data('account-id');
            // Fallback to window variable if data attribute is not available
            if (!accountId && window.currentAccountId) {
                accountId = window.currentAccountId;
            }
            console.log('Create modal shown, accountId from data:', $('#contactPersonsModal').data('account-id'));
            console.log('Create modal shown, accountId from window:', window.currentAccountId);
            console.log('Create modal shown, final accountId:', accountId);
            if (accountId) {
                await this.loadAddressesForAccount(accountId, '#contactPersonAddressId');
            } else {
                console.error('AccountId not found when opening create modal!');
            }
        });

        // Load addresses when edit contact person modal is shown
        $('#editContactPersonModal').on('shown.bs.modal', async () => {
            let accountId = $('#contactPersonsModal').data('account-id');
            // Fallback to window variable if data attribute is not available
            if (!accountId && window.currentAccountId) {
                accountId = window.currentAccountId;
            }
            console.log('Edit modal shown, accountId from data:', $('#contactPersonsModal').data('account-id'));
            console.log('Edit modal shown, accountId from window:', window.currentAccountId);
            console.log('Edit modal shown, final accountId:', accountId);
            if (accountId) {
                await this.loadAddressesForAccount(accountId, '#editContactPersonAddressId');
            } else {
                console.error('AccountId not found when opening edit modal!');
            }
        });
    }

    initializeFilters() {
        // Set default values
        $('#statusFilter').val('');
        $('#sortBy').val('companyName');
        $('#searchInput').val('');
    }

    // Load all accounts
    async loadAccounts() {
        try {
            this.showLoading(true);
            const response = await $.ajax({
                url: `${this.baseUrl}/GetAllAccounts`,
                type: 'GET',
                dataType: 'json'
            });
            
            // Ensure all accounts have valid IDs
            this.filteredData = (response || []).filter(account => {
                if (!account || !account.id) {
                    console.warn('Invalid account data:', account);
                    return false;
                }
                return true;
            });
            
            this.totalCount = this.filteredData.length;
            this.currentPage = 1;
            this.applyFilters();
        } catch (error) {
            this.showAlert('Error loading accounts: ' + error.message, 'danger');
        } finally {
            this.showLoading(false);
        }
    }

    // Apply search and filters
    applyFilters() {
        const searchTerm = $('#searchInput').val().toLowerCase();
        const statusFilter = $('#statusFilter').val();
        const sortBy = $('#sortBy').val();

        let filtered = this.filteredData.filter(account => {
            // Search filter
            const matchesSearch = !searchTerm || 
                account.companyName.toLowerCase().includes(searchTerm) ||
                (account.contactPerson && account.contactPerson.toLowerCase().includes(searchTerm)) ||
                account.email.toLowerCase().includes(searchTerm);

            // Status filter
            const matchesStatus = !statusFilter || account.isActive.toString() === statusFilter;

            return matchesSearch && matchesStatus;
        });

        // Sort data
        filtered = this.sortData(filtered, sortBy);

        this.displayAccounts(filtered);
        this.updatePagination(filtered.length);
    }

    // Sort data based on selected criteria
    sortData(data, sortBy) {
        return data.sort((a, b) => {
            switch (sortBy) {
                case 'companyName':
                    return a.companyName.localeCompare(b.companyName);
                case 'createdDate':
                    return new Date(b.createdDate) - new Date(a.createdDate);
                case 'contactPerson':
                    const personA = a.contactPerson || '';
                    const personB = b.contactPerson || '';
                    return personA.localeCompare(personB);
                default:
                    return 0;
            }
        });
    }

    // Clear all filters
    clearFilters() {
        $('#searchInput').val('');
        $('#statusFilter').val('');
        $('#sortBy').val('companyName');
        this.applyFilters();
    }

    // Display accounts in table
    displayAccounts(accounts) {
        const tbody = $('#accountsTable tbody');
        tbody.empty();

        if (accounts && accounts.length > 0) {
            const startIndex = (this.currentPage - 1) * this.pageSize;
            const endIndex = startIndex + this.pageSize;
            const pageAccounts = accounts.slice(startIndex, endIndex);

            pageAccounts.forEach(account => {
                if (!account.id) {
                    console.error('Account without ID:', account);
                    return;
                }
                const statusBadge = this.getStatusBadge(account.isActive);
                const accountId = account.id.toString();
                const row = `
                    <tr data-id="${accountId}" class="hover-lift">
                        <td>
                            <strong>${this.escapeHtml(account.companyName)}</strong>
                        </td>
                        <td>
                            ${this.escapeHtml(account.contactPerson || 'N/A')}
                        </td>
                        <td>
                            <a href="mailto:${account.email}" class="text-decoration-none">
                                ${this.escapeHtml(account.email)}
                            </a>
                        </td>
                        <td>
                            ${this.escapeHtml(account.phoneNumber || 'N/A')}
                        </td>
                        <td>
                            ${this.escapeHtml(account.taxOffice || 'N/A')}
                        </td>
                        <td>${statusBadge}</td>
                        <td class="text-center">
                            <div class="action-buttons">
                                <button class="btn btn-outline-primary btn-sm contact-persons-btn" 
                                        data-id="${accountId}" title="Kontakt Kişiler" type="button">
                                    <i class="fas fa-users"></i>
                                </button>
                                <button class="btn btn-outline-info btn-sm view-account-btn" 
                                        data-id="${accountId}" title="View Details" type="button">
                                    <i class="fas fa-eye"></i>
                                </button>
                                <button class="btn btn-outline-warning btn-sm edit-account-btn" 
                                        data-id="${accountId}" title="Edit Client" type="button">
                                    <i class="fas fa-edit"></i>
                                </button>
                                <button class="btn btn-outline-danger btn-sm delete-account-btn" 
                                        data-id="${accountId}" title="Delete Client" type="button">
                                    <i class="fas fa-trash"></i>
                                </button>
                            </div>
                        </td>
                    </tr>
                `;
                tbody.append(row);
            });
        } else {
            tbody.append(`
                <tr>
                    <td colspan="7" class="text-center">
                        <div class="empty-state py-4">
                            <i class="fas fa-search fa-2x text-muted mb-2"></i>
                            <p class="text-muted mb-0">No clients found matching your criteria.</p>
                        </div>
                    </td>
                </tr>
            `);
        }

        this.updateCounts(accounts.length);
    }

    // Update pagination controls
    updatePagination(totalFiltered) {
        const totalPages = Math.ceil(totalFiltered / this.pageSize);
        const startItem = (this.currentPage - 1) * this.pageSize + 1;
        const endItem = Math.min(this.currentPage * this.pageSize, totalFiltered);

        $('#showingCount').text(`${startItem}-${endItem}`);
        $('#totalCount').text(totalFiltered);

        $('#prevPage').prop('disabled', this.currentPage === 1);
        $('#nextPage').prop('disabled', this.currentPage >= totalPages);
    }

    // Previous page
    previousPage() {
        if (this.currentPage > 1) {
            this.currentPage--;
            this.applyFilters();
        }
    }

    // Next page
    nextPage() {
        const totalPages = Math.ceil(this.totalCount / this.pageSize);
        if (this.currentPage < totalPages) {
            this.currentPage++;
            this.applyFilters();
        }
    }

    // Update counts display
    updateCounts(filteredCount) {
        this.totalCount = filteredCount;
        this.updatePagination(filteredCount);
    }

    // Get status badge HTML
    getStatusBadge(isActive) {
        const statusClass = isActive ? 'status-approved' : 'status-cancelled';
        const statusText = isActive ? 'Active' : 'Inactive';
        
        return `<span class="status-badge ${statusClass}">${statusText}</span>`;
    }

    async createAccount(e) {
        e.preventDefault();

        const formData = new FormData(e.target);
        const data = Object.fromEntries(formData.entries());

        const mappedData = {
            companyName: data.CompanyName,
            contactPerson: data.ContactPerson,
            email: data.Email,
            phoneNumber: data.PhoneNumber,
            taxOffice: data.TaxOffice,
            taxNumber: data.TaxNumber,
            isActive: data.IsActive === 'on'
        };

        console.log('Creating account with data:', mappedData);

        try {
            const response = await $.ajax({
                url: `${this.baseUrl}/Create`,
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify(mappedData),
                dataType: 'json'
            });

            $('#createAccountModal').modal('hide');
            this.showAlert(response.message || 'Client created!', 'success');
            this.loadAccounts();
            e.target.reset();
        } catch (error) {
            console.error('Create error:', error);
            const msg = error.responseJSON?.message || error.statusText || error.message || "Unknown error";
            this.showAlert('Error creating client: ' + msg, 'danger');
        }
    }


    // Edit account
    editAccount(id) {
        console.log('editAccount called with ID:', id);
        
        if (!id || id === 'undefined' || id === undefined) {
            console.error('Invalid ID in editAccount:', id);
            this.showAlert('Invalid account ID', 'danger');
            return;
        }
        
        const account = this.filteredData.find(a => a.id.toString() === id.toString());
        if (account) {
            this.populateEditForm(account);
            $('#editAccountModal').modal('show');
        } else {
            console.error('Account not found for ID:', id);
            this.showAlert('Account not found', 'danger');
        }
    }

    // Populate edit form
    populateEditForm(account) {
        $('#EditId').val(account.id);
        $('#EditCompanyName').val(account.companyName);
        $('#EditContactPerson').val(account.contactPerson || '');
        $('#EditEmail').val(account.email);
        $('#EditPhoneNumber').val(account.phoneNumber || '');
        $('#EditTaxOffice').val(account.taxOffice || '');
        $('#EditTaxNumber').val(account.taxNumber || '');
        $('#EditIsActive').prop('checked', account.isActive);
    }

    // Update account
    async updateAccount(e) {
        e.preventDefault();
        
        const formData = new FormData(e.target);
        const data = Object.fromEntries(formData.entries());
        
        const mappedData = {
            id: data.Id,
            companyName: data.CompanyName,
            contactPerson: data.ContactPerson,
            email: data.Email,
            phoneNumber: data.PhoneNumber,
            taxOffice: data.TaxOffice,
            taxNumber: data.TaxNumber,
            isActive: data.IsActive === 'on'
        };
        
        console.log('Updating account with data:', mappedData);
        
        try {
            const response = await $.ajax({
                url: `${this.baseUrl}/Update`,
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify(mappedData),
                dataType: 'json'
            });

            $('#editAccountModal').modal('hide');
            this.showAlert(response.message || 'Client updated successfully!', 'success');
            this.loadAccounts();
        } catch (error) {
            console.error('Update error:', error);
            const msg = error.responseJSON?.message || error.statusText || error.message || 'Unknown error';
            this.showAlert('Error updating client: ' + msg, 'danger');
        }
    }

    // View account details
    async viewAccountDetails(id) {
        console.log('viewAccountDetails called with ID:', id);
        
        if (!id || id === 'undefined' || id === undefined) {
            console.error('Invalid ID in viewAccountDetails:', id);
            this.showAlert('Invalid account ID', 'danger');
            return;
        }
        
        try {
            const response = await $.ajax({
                url: `${this.baseUrl}/GetById`,
                type: 'GET',
                data: { id: id.toString() },
                dataType: 'json'
            });
            
            this.populateDetailsModal(response);
            $('#accountDetailsModal').modal('show');
            $('#accountDetailsModal').data('account-id', id);
        } catch (error) {
            const msg = error.responseJSON?.message || error.message || 'Unknown error';
            this.showAlert('Error loading client details: ' + msg, 'danger');
        }
    }

    // Populate details modal
    populateDetailsModal(data) {
        $('#DetailsCompanyName').text(data.companyName || 'N/A');
        $('#DetailsContactPerson').text(data.contactPerson || 'N/A');
        $('#DetailsEmail').text(data.email || 'N/A');
        $('#DetailsPhoneNumber').text(data.phoneNumber || 'N/A');
        $('#DetailsTaxOffice').text(data.taxOffice || 'N/A');
        $('#DetailsTaxNumber').text(data.taxNumber || 'N/A');
        $('#DetailsIsActive').html(this.getStatusBadge(data.isActive));
        $('#DetailsCreatedDate').text(data.createdDate ? 
            new Date(data.createdDate).toLocaleDateString('tr-TR') : 'N/A');
    }

    // Show delete confirmation
    showDeleteConfirmation(id) {
        console.log('showDeleteConfirmation called with ID:', id);
        
        if (!id || id === 'undefined' || id === undefined) {
            console.error('Invalid ID in showDeleteConfirmation:', id);
            this.showAlert('Invalid account ID', 'danger');
            return;
        }
        
        $('#deleteConfirmModal').modal('show');
        $('#confirmDelete').off('click').on('click', () => this.deleteAccount(id));
    }

    // Delete account
    async deleteAccount(id) {
        console.log('deleteAccount called with ID:', id);
        
        if (!id || id === 'undefined' || id === undefined) {
            console.error('Invalid ID in deleteAccount:', id);
            this.showAlert('Invalid account ID', 'danger');
            return;
        }
        
        try {
            await $.ajax({
                url: `${this.baseUrl}/Delete`,
                type: 'POST',
                data: { id: id.toString() }
            });

            $('#deleteConfirmModal').modal('hide');
            this.showAlert('Client deleted successfully!', 'success');
            this.loadAccounts();
        } catch (error) {
            console.error('Delete error:', error);
            const msg = error.responseJSON?.message || error.statusText || error.message || 'Unknown error';
            this.showAlert('Error deleting client: ' + msg, 'danger');
        }
    }


    // Export clients
    async exportClients() {
        try {
            this.showAlert('Exporting clients...', 'info');
            // Implementation for exporting clients
            // This would typically call an export endpoint
        } catch (error) {
            this.showAlert('Error exporting clients: ' + error.message, 'danger');
        }
    }

    // Show loading spinner
    showLoading(show) {
        if (show) {
            $('#loadingSpinner').show();
            $('#accountsTable').hide();
        } else {
            $('#loadingSpinner').hide();
            $('#accountsTable').show();
        }
    }

    // Show alert message
    showAlert(message, type) {
        const alertHtml = `
            <div class="alert alert-${type} alert-dismissible fade show" role="alert">
                <i class="fas fa-${this.getAlertIcon(type)} me-2"></i>
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>
        `;
        
        $('#alertContainer').html(alertHtml);
        
        // Auto-dismiss after 5 seconds
        setTimeout(() => {
            $('.alert').fadeOut();
        }, 5000);
    }

    // Get alert icon based on type
    getAlertIcon(type) {
        switch (type) {
            case 'success': return 'check-circle';
            case 'danger': return 'exclamation-triangle';
            case 'warning': return 'exclamation-triangle';
            case 'info': return 'info-circle';
            default: return 'info-circle';
        }
    }

    // Escape HTML to prevent XSS
    escapeHtml(text) {
        if (!text) return '';
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    // Debounce function for search input
    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

    // Contact Persons Management
    async showContactPersons(accountId) {
        try {
            console.log('showContactPersons called with accountId:', accountId);
            const response = await $.ajax({
                url: `/ContactPersons/GetByAccountId?accountId=${accountId}`,
                type: 'GET',
                dataType: 'json'
            });
            
            // AccountId'yi hem data attribute olarak hem de window'a kaydet
            $('#contactPersonsModal').data('account-id', accountId);
            window.currentAccountId = accountId;
            console.log('AccountId saved to modal:', accountId);
            
            this.loadContactPersonsTable(response || []);
            // Addresses will be loaded when create/edit modals are shown
            $('#contactPersonsModal').modal('show');
        } catch (error) {
            this.showAlert('Kontakt kişiler yüklenirken hata oluştu: ' + error.message, 'danger');
        }
    }

    async loadAddressesForAccount(accountId, targetSelectId = null) {
        try {
            console.log('Loading addresses for accountId:', accountId);
            const response = await $.ajax({
                url: `/Addresses/GetByAccount?accountId=${accountId}`,
                type: 'GET',
                dataType: 'json'
            });
            
            console.log('Addresses response:', response);
            
            // Check if response is an error object
            if (response && response.success === false) {
                console.error('Error from server:', response.message);
                this.showAlert('Adresler yüklenirken hata oluştu: ' + (response.message || 'Bilinmeyen hata'), 'danger');
                return;
            }
            
            // If targetSelectId is provided, only update that select, otherwise update both
            const selectIds = targetSelectId ? [targetSelectId] : ['#contactPersonAddressId', '#editContactPersonAddressId'];
            
            selectIds.forEach(selectId => {
                const addressSelect = $(selectId);
                if (addressSelect.length > 0) {
                    addressSelect.empty();
                    addressSelect.append('<option value="">-- Adres seçin --</option>');
                    
                    // Check if response is an array
                    if (Array.isArray(response) && response.length > 0) {
                        response.forEach(addr => {
                            const option = $('<option></option>');
                            option.val(addr.id);
                            const addressText = addr.addressName || addr.addressLine1 || addr.addressLine || 'Adres';
                            option.text(addressText);
                            addressSelect.append(option);
                        });
                        console.log(`Loaded ${response.length} addresses into ${selectId}`);
                    } else {
                        console.log('No addresses found for accountId:', accountId, 'Response:', response);
                    }
                } else {
                    console.log('Select element not found:', selectId);
                }
            });
        } catch (error) {
            console.error('Error loading addresses:', error);
            this.showAlert('Adresler yüklenirken hata oluştu: ' + (error.message || 'Bilinmeyen hata'), 'danger');
        }
    }

    loadContactPersonsTable(contactPersons) {
        const tbody = $('#contactPersonsTable tbody');
        tbody.empty();
        
        if (contactPersons && contactPersons.length > 0) {
            contactPersons.forEach(cp => {
                const row = `
                    <tr data-id="${cp.id}">
                        <td>${this.escapeHtml(cp.name)}</td>
                        <td>${this.escapeHtml(cp.title || 'N/A')}</td>
                        <td>${this.escapeHtml(cp.phone || 'N/A')}</td>
                        <td>${this.escapeHtml(cp.email || 'N/A')}</td>
                        <td>${this.escapeHtml(cp.addressName || 'N/A')}</td>
                        <td>
                            <span class="badge ${cp.isActive ? 'bg-success' : 'bg-secondary'}">
                                ${cp.isActive ? 'Aktif' : 'Pasif'}
                            </span>
                        </td>
                        <td class="text-center">
                            <button class="btn btn-outline-warning btn-sm edit-contact-person-btn" 
                                    data-id="${cp.id}" title="Düzenle" type="button">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button class="btn btn-outline-danger btn-sm delete-contact-person-btn" 
                                    data-id="${cp.id}" title="Sil" type="button">
                                <i class="fas fa-trash"></i>
                            </button>
                        </td>
                    </tr>
                `;
                tbody.append(row);
            });
        } else {
            tbody.append(`
                <tr>
                    <td colspan="7" class="text-center text-muted">
                        Henüz kontakt kişi eklenmemiş.
                    </td>
                </tr>
            `);
        }
    }

    // Contact Person CRUD
    async createContactPerson(e) {
        e.preventDefault();
        const accountId = $('#contactPersonsModal').data('account-id');
        const formData = {
            AccountId: accountId,
            AddressId: $('#contactPersonAddressId').val(),
            Name: $('#contactPersonName').val(),
            Phone: $('#contactPersonPhone').val() || null,
            Email: $('#contactPersonEmail').val() || null,
            Title: $('#contactPersonTitle').val() || null,
            IsActive: $('#contactPersonIsActive').is(':checked')
        };

        try {
            const response = await $.ajax({
                url: '/ContactPersons/Create',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(formData),
                dataType: 'json'
            });

            if (response.success) {
                this.showAlert('Kontakt kişi başarıyla eklendi', 'success');
                $('#createContactPersonForm')[0].reset();
                $('#createContactPersonModal').modal('hide');
                this.showContactPersons(accountId);
            } else {
                this.showAlert(response.message || 'Kontakt kişi eklenirken hata oluştu', 'danger');
            }
        } catch (error) {
            this.showAlert('Kontakt kişi eklenirken hata oluştu: ' + error.message, 'danger');
        }
    }

    async editContactPerson(id) {
        try {
            const response = await $.ajax({
                url: `/ContactPersons/GetById?id=${id}`,
                type: 'GET',
                dataType: 'json'
            });

            if (response) {
                $('#editContactPersonId').val(response.id);
                $('#editContactPersonName').val(response.name);
                $('#editContactPersonPhone').val(response.phone || '');
                $('#editContactPersonEmail').val(response.email || '');
                $('#editContactPersonTitle').val(response.title || '');
                $('#editContactPersonIsActive').prop('checked', response.isActive);
                
                const accountId = $('#contactPersonsModal').data('account-id');
                await this.loadAddressesForAccount(accountId, '#editContactPersonAddressId');
                
                // Set address after addresses are loaded (use setTimeout to ensure addresses are loaded)
                setTimeout(() => {
                    $('#editContactPersonAddressId').val(response.addressId);
                }, 100);
                
                $('#editContactPersonModal').modal('show');
            }
        } catch (error) {
            this.showAlert('Kontakt kişi bilgileri yüklenirken hata oluştu: ' + error.message, 'danger');
        }
    }

    async updateContactPerson(e) {
        e.preventDefault();
        const formData = {
            Id: $('#editContactPersonId').val(),
            AccountId: $('#contactPersonsModal').data('account-id'),
            AddressId: $('#editContactPersonAddressId').val(),
            Name: $('#editContactPersonName').val(),
            Phone: $('#editContactPersonPhone').val() || null,
            Email: $('#editContactPersonEmail').val() || null,
            Title: $('#editContactPersonTitle').val() || null,
            IsActive: $('#editContactPersonIsActive').is(':checked')
        };

        try {
            const response = await $.ajax({
                url: '/ContactPersons/Update',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(formData),
                dataType: 'json'
            });

            if (response.success) {
                this.showAlert('Kontakt kişi başarıyla güncellendi', 'success');
                $('#editContactPersonModal').modal('hide');
                const accountId = $('#contactPersonsModal').data('account-id');
                this.showContactPersons(accountId);
            } else {
                this.showAlert(response.message || 'Kontakt kişi güncellenirken hata oluştu', 'danger');
            }
        } catch (error) {
            this.showAlert('Kontakt kişi güncellenirken hata oluştu: ' + error.message, 'danger');
        }
    }

    async deleteContactPerson(id) {
        if (!confirm('Bu kontakt kişiyi silmek istediğinizden emin misiniz?')) {
            return;
        }

        try {
            const response = await $.ajax({
                url: '/ContactPersons/Delete',
                type: 'POST',
                data: { id: id },
                dataType: 'json'
            });

            if (response.success) {
                this.showAlert('Kontakt kişi başarıyla silindi', 'success');
                const accountId = $('#contactPersonsModal').data('account-id');
                this.showContactPersons(accountId);
            } else {
                this.showAlert(response.message || 'Kontakt kişi silinirken hata oluştu', 'danger');
            }
        } catch (error) {
            this.showAlert('Kontakt kişi silinirken hata oluştu: ' + error.message, 'danger');
        }
    }
}

// Initialize when document is ready
$(document).ready(function() {
    new AccountsManager();
}); 