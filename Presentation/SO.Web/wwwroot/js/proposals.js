// Proposals Management System
class ProposalsManager {
    constructor() {
        this.baseUrl = '/Proposals';
        this.currentPage = 1;
        this.pageSize = 10;
        this.totalCount = 0;
        this.filteredData = [];
        this.initializeEventListeners();
        this.initializeFilters();
    }

    initializeEventListeners() {
        // Load proposals on page load
        if ($('#proposalsTable').length) {
            this.loadProposals();
        }

        // Search functionality
        $('#searchInput').on('input', this.debounce(() => this.applyFilters(), 300));
        $('#searchBtn').on('click', () => this.applyFilters());
        
        // Filter changes
        $('#statusFilter, #dateFilter').on('change', () => this.applyFilters());
        
        // Clear filters
        $('#clearFilters').on('click', () => this.clearFilters());
        
        // Refresh button
        $('#refreshBtn').on('click', () => this.loadProposals());
        
        // Export all button (rendered only if authorized)
        $('#exportAllBtn').on('click', () => {
            this.exportAllProposals();
        });
        
        // Pagination
        $('#prevPage').on('click', () => this.previousPage());
        $('#nextPage').on('click', () => this.nextPage());

        // Export to Word (button rendered only if authorized)
        $(document).on('click', '.export-proposal-btn', (e) => {
            e.preventDefault();
            const id = $(e.currentTarget).data('id');
            this.exportToWord(id);
        });

        // Preview from table button
        $(document).on('click', '.view-proposal-btn', (e) => {
            e.preventDefault();
            const id = $(e.currentTarget).data('id');
            if (id) {
                window.location.href = `${this.baseUrl}/Preview/${id}`;
            }
        });

        // Clicking the entire project-code cell opens preview
        $(document).on('click', '.proposal-code-cell', (e) => {
            const $row = $(e.currentTarget).closest('tr');
            const id = $row.data('id');
            if (id) {
                window.location.href = `${this.baseUrl}/Preview/${id}`;
            }
        });

        // Delete buttons (button rendered only if authorized)
        $(document).on('click', '.delete-proposal-btn', (e) => {
            e.preventDefault();
            const id = $(e.currentTarget).data('id');
            this.showDeleteConfirmation(id);
        });

        // Edit from modal
        $('#editFromModal').on('click', () => {
            const id = $('#proposalDetailsModal').data('proposal-id');
            if (id) {
                window.location.href = `${this.baseUrl}/Edit/${id}`;
            }
        });

        // Status change handler
        $(document).on('change', '.status-dropdown', (e) => {
            const $dropdown = $(e.target);
            const proposalId = $dropdown.data('proposal-id');
            const newStatus = $dropdown.val();
            const originalStatus = $dropdown.data('original-status');
            
            this.updateProposalStatus(proposalId, newStatus, $dropdown, originalStatus);
        });
    }

    initializeFilters() {
        // Set default values
        $('#statusFilter').val('');
        $('#dateFilter').val('');
        $('#searchInput').val('');
    }

    // Load all proposals
    async loadProposals() {
        try {
            this.showLoading(true);
            const response = await $.ajax({
                url: `${this.baseUrl}/GetAllProposals`,
                type: 'GET',
                dataType: 'json'
            }).catch(xhr => this.handleAjaxError(xhr));
            
            this.filteredData = response || [];
            this.totalCount = this.filteredData.length;
            this.currentPage = 1;
            this.applyFilters();
        } catch (error) {
            this.showAlert('Error loading proposals: ' + error.message, 'danger');
        } finally {
            this.showLoading(false);
        }
    }

    // Apply search and filters
    applyFilters() {
        const searchTerm = $('#searchInput').val().toLowerCase();
        const statusFilter = $('#statusFilter').val();
        const dateFilter = $('#dateFilter').val();

        let filtered = this.filteredData.filter(proposal => {
            // Search filter
            const matchesSearch = !searchTerm || 
                proposal.proposalName.toLowerCase().includes(searchTerm) ||
                proposal.companyName.toLowerCase().includes(searchTerm) ||
                (proposal.proposalCode && proposal.proposalCode.toLowerCase().includes(searchTerm));

            // Status filter
            const matchesStatus = !statusFilter || proposal.status === statusFilter;

            // Date filter
            const matchesDate = !dateFilter || this.matchesDateFilter(proposal.proposalDate, dateFilter);

            return matchesSearch && matchesStatus && matchesDate;
        });

        this.displayProposals(filtered);
        this.updatePagination(filtered.length);
    }

    // Check if proposal date matches filter
    matchesDateFilter(proposalDate, filter) {
        const date = new Date(proposalDate);
        const now = new Date();
        
        switch (filter) {
            case 'today':
                return this.isSameDay(date, now);
            case 'week':
                const weekAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
                return date >= weekAgo;
            case 'month':
                const monthAgo = new Date(now.getTime() - 30 * 24 * 60 * 60 * 1000);
                return date >= monthAgo;
            case 'quarter':
                const quarterAgo = new Date(now.getTime() - 90 * 24 * 60 * 60 * 1000);
                return date >= quarterAgo;
            case 'year':
                const yearAgo = new Date(now.getTime() - 365 * 24 * 60 * 60 * 1000);
                return date >= yearAgo;
            default:
                return true;
        }
    }

    isSameDay(date1, date2) {
        return date1.getFullYear() === date2.getFullYear() &&
               date1.getMonth() === date2.getMonth() &&
               date1.getDate() === date2.getDate();
    }

    // Clear all filters
    clearFilters() {
        $('#searchInput').val('');
        $('#statusFilter').val('');
        $('#dateFilter').val('');
        this.applyFilters();
    }

    // Display proposals in table
    displayProposals(proposals) {
        const tbody = $('#proposalsTable tbody');
        tbody.empty();

        if (proposals && proposals.length > 0) {
            const startIndex = (this.currentPage - 1) * this.pageSize;
            const endIndex = startIndex + this.pageSize;
            const pageProposals = proposals.slice(startIndex, endIndex);

            pageProposals.forEach(proposal => {
                const statusDropdown = this.getStatusDropdown(proposal.id, proposal.status);
                const row = `
                    <tr data-id="${proposal.id}" class="hover-lift">
                        <td class="proposal-code-cell">
                            <div class="d-flex align-items-center">
                                <i class="fas fa-barcode text-dark me-2"></i>
                                <a href="${this.baseUrl}/Preview/${proposal.id}" class="text-primary fw-bold mb-0 view-proposal-btn" data-id="${proposal.id}" title="Teklifi Önizle">
                                    <code class="text-primary fw-bold mb-0">
                                        ${proposal.proposalCode || 'N/A'}
                                    </code>
                                </a>
                            </div>
                        </td>
                        <td>
                            <strong>${this.escapeHtml(proposal.proposalName)}</strong>
                        </td>
                        <td>
                            ${this.escapeHtml(proposal.companyName)}
                        </td>
                        <td>
                            ${new Date(proposal.proposalDate).toLocaleDateString('tr-TR')}
                        </td>
                        <td>${statusDropdown}</td>
                        <td class="text-center">
                            <div class="action-buttons">
                                <a href="${this.baseUrl}/Edit/${proposal.id}" class="btn btn-outline-primary btn-sm" 
                                   title="Düzenle">
                                    <i class="fas fa-edit"></i>
                                </a>
                                <button class="btn btn-outline-success btn-sm export-proposal-btn" 
                                        data-id="${proposal.id}" title="Word'e Aktar">
                                    <i class="fas fa-file-word"></i>
                                </button>
                                <button class="btn btn-outline-danger btn-sm delete-proposal-btn" 
                                        data-id="${proposal.id}" title="Sil">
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
                    <td colspan="6" class="text-center">
                        <div class="empty-state py-4">
                            <i class="fas fa-search fa-2x text-muted mb-2"></i>
                            <p class="text-muted mb-0">No proposals found matching your criteria.</p>
                        </div>
                    </td>
                </tr>
            `);
        }

        this.updateCounts(proposals.length);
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

    // Get status dropdown HTML
    getStatusDropdown(proposalId, currentStatus) {
        const statusClass = this.getStatusClass(currentStatus);
        const statusOptions = [
            { value: 1, label: 'Taslak', key: 'Draft' },
            { value: 2, label: 'Gönderildi', key: 'Sent' },
            { value: 3, label: 'Onaylandı', key: 'Approved' },
            { value: 4, label: 'Reddedildi', key: 'Rejected' },
            { value: 5, label: 'İptal Edildi', key: 'Cancelled' }
        ];
        
        // Get the correct value for current status
        const currentValue = this.getStatusValueFromKey(currentStatus);
        
        const options = statusOptions.map(opt => 
            `<option value="${opt.value}" ${opt.value === currentValue ? 'selected' : ''}>${opt.label}</option>`
        ).join('');
        
        return `
            <select class="form-select form-select-sm status-dropdown ${statusClass}" 
                    data-proposal-id="${proposalId}" 
                    data-original-status="${currentStatus}"
                    style="min-width: 110px; max-width: 130px; font-size: 0.85rem; border-radius: 8px; padding: 0.25rem 0.5rem;">
                ${options}
            </select>
        `;
    }

    // Get status badge HTML (for modal)
    getStatusBadge(status) {
        const statusClass = this.getStatusClass(status);
        const statusText = this.getStatusText(status);
        
        return `<span class="status-badge ${statusClass}">${statusText}</span>`;
    }

    // Get status text in Turkish
    getStatusText(status) {
        const statusKey = typeof status === 'string' ? status : status.toString();
        const statusMap = {
            'Draft': 'Taslak',
            'Sent': 'Gönderildi',
            'Approved': 'Onaylandı',
            'Rejected': 'Reddedildi',
            'Cancelled': 'İptal Edildi',
            '1': 'Taslak',
            '2': 'Gönderildi',
            '3': 'Onaylandı',
            '4': 'Reddedildi',
            '5': 'İptal Edildi'
        };
        return statusMap[statusKey] || statusKey;
    }

    // Get status CSS class
    getStatusClass(status) {
        switch (status.toLowerCase()) {
            case 'draft': return 'status-draft';
            case 'sent': return 'status-sent';
            case 'approved': return 'status-approved';
            case 'rejected': return 'status-rejected';
            case 'cancelled': return 'status-cancelled';
            default: return 'status-draft';
        }
    }

    // View proposal details
    async viewProposalDetails(id) {
        try {
            const response = await $.ajax({
                url: `${this.baseUrl}/GetById/${id}`,
                type: 'GET',
                dataType: 'json'
            });
            
            this.populateDetailsModal(response);
            $('#proposalDetailsModal').modal('show');
            $('#proposalDetailsModal').data('proposal-id', id);
        } catch (error) {
            this.showAlert('Error loading proposal details: ' + error.message, 'danger');
        }
    }

    // Populate details modal
    populateDetailsModal(data) {
        $('#DetailsProposalName').text(data.proposalName || 'N/A');
        $('#DetailsCompanyName').text(data.companyName || 'N/A');
        $('#DetailsPreparedBy').text(data.preparedBy || 'N/A');
        $('#DetailsProposalDate').text(new Date(data.proposalDate).toLocaleDateString('tr-TR') || 'N/A');
        $('#DetailsStatus').html(this.getStatusBadge(data.status));
        $('#DetailsProjectDescription').text(data.projectDescription || 'N/A');
        $('#DetailsStatementOfNeed').text(data.statementOfNeed || 'N/A');
    }

    // Show delete confirmation
    showDeleteConfirmation(id) {
        $('#deleteConfirmModal').modal('show');
        $('#confirmDelete').off('click').on('click', () => this.deleteProposal(id));
    }

    // Delete proposal
    async deleteProposal(id) {
        try {
            const token = $('input[name="__RequestVerificationToken"]').val();
            
            const response = await $.ajax({
                url: `${this.baseUrl}/Delete/${id}`,
                type: 'POST',
                data: { 
                    id: id,
                    __RequestVerificationToken: token
                },
                dataType: 'json'
            });

            $('#deleteConfirmModal').modal('hide');
            
            if (response.success) {
                this.showAlert('Teklif başarıyla silindi!', 'success');
                await this.loadProposals();
            } else {
                this.showAlert(response.message || 'Teklif silinirken hata oluştu', 'danger');
            }
        } catch (error) {
            $('#deleteConfirmModal').modal('hide');
            this.showAlert('Teklif silinirken hata oluştu: ' + (error.responseJSON?.message || error.message), 'danger');
        }
    }

    // Update proposal status
    async updateProposalStatus(proposalId, newStatus, $dropdown, originalStatus) {
        try {
            // Show loading state
            $dropdown.prop('disabled', true);
            const originalHtml = $dropdown.html();
            $dropdown.html('<option>Güncelleniyor...</option>');

            const response = await $.ajax({
                url: `${this.baseUrl}/UpdateProposalStatus`,
                type: 'POST',
                data: { 
                    proposalId: proposalId, 
                    status: newStatus 
                },
                dataType: 'json'
            });

            if (response.success) {
                // Update the dropdown with new status class
                const statusKey = this.getStatusKeyFromValue(newStatus);
                const newClass = this.getStatusClass(statusKey);
                
                // Remove all status classes and add new one
                $dropdown.removeClass('status-draft status-sent status-approved status-rejected status-cancelled');
                $dropdown.addClass(newClass);
                $dropdown.data('original-status', statusKey);
                
                this.showAlert('Durum başarıyla güncellendi!', 'success');
                
                // Reload to ensure data consistency
                setTimeout(() => this.loadProposals(), 1000);
            } else {
                // Revert on error
                $dropdown.html(originalHtml);
                $dropdown.val(this.getStatusValueFromKey(originalStatus));
                this.showAlert(response.message || 'Durum güncellenirken hata oluştu', 'danger');
            }
        } catch (error) {
            // Revert on error
            $dropdown.html(originalHtml);
            $dropdown.val(this.getStatusValueFromKey(originalStatus));
            this.showAlert('Durum güncellenirken hata oluştu: ' + error.message, 'danger');
        } finally {
            $dropdown.prop('disabled', false);
        }
    }

    // Get status key from value
    getStatusKeyFromValue(value) {
        const statusMap = {
            '1': 'Draft',
            '2': 'Sent',
            '3': 'Approved',
            '4': 'Rejected',
            '5': 'Cancelled'
        };
        return statusMap[value] || 'Draft';
    }

    // Get status value from key
    getStatusValueFromKey(key) {
        const statusMap = {
            'Draft': 1,
            'Sent': 2,
            'Approved': 3,
            'Rejected': 4,
            'Cancelled': 5
        };
        return statusMap[key] || 1;
    }

    // Export to Word
    async exportToWord(id) {
        try {
            const response = await $.ajax({
                url: `${this.baseUrl}/ExportToWord/${id}`,
                type: 'GET',
                xhrFields: {
                    responseType: 'blob'
                }
            }).catch(xhr => this.handleAjaxError(xhr));

            // Create download link
            const blob = new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' });
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = `proposal-${id}.docx`;
            document.body.appendChild(a);
            a.click();
            window.URL.revokeObjectURL(url);
            document.body.removeChild(a);

            this.showAlert('Proposal exported successfully!', 'success');
        } catch (error) {
            this.showAlert('Error exporting proposal: ' + error.message, 'danger');
        }
    }

    // Centralized AJAX error handler
    handleAjaxError(xhr) {
        if (!xhr) return;
        if (xhr.status === 403) {
            this.showAlert('You do not have permission to perform this action.', 'warning');
        } else if (xhr.status === 401) {
            this.showAlert('Please login to continue.', 'info');
        } else {
            const msg = (xhr.responseJSON && xhr.responseJSON.error) ? xhr.responseJSON.error : 'Unexpected error occurred.';
            this.showAlert(msg, 'danger');
        }
    }

    // Export all proposals
    async exportAllProposals() {
        try {
            this.showAlert('Exporting all proposals...', 'info');
            // Implementation for exporting all proposals
            // This would typically call a bulk export endpoint
        } catch (error) {
            this.showAlert('Error exporting proposals: ' + error.message, 'danger');
        }
    }

    // Show loading spinner
    showLoading(show) {
        if (show) {
            $('#loadingSpinner').show();
            $('#proposalsTable').hide();
        } else {
            $('#loadingSpinner').hide();
            $('#proposalsTable').show();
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
}

// Initialize when document is ready
$(document).ready(function() {
    new ProposalsManager();
}); 