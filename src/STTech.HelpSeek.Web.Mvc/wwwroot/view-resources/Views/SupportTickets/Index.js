(function ($) {
    var _ticketService = abp.services.app.supportTicket,
        l = abp.localization.getSource("HelpSeek"),
        _$table = $("#SupportTicketsTable");

    var _$ticketsTable = _$table.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        listAction: {
            ajaxFunction: _ticketService.getAll,
            inputFilter: function () {
                var filter = {};
                filter.keyword = $("#SearchKeyword").val();
                var statusVal = $("#SearchStatus").val();
                if (statusVal) {
                    filter.status = parseInt(statusVal);
                }
                return filter;
            }
        },
        buttons: [
            {
                name: "refresh",
                text: '<i class="fas fa-redo-alt"></i>',
                action: function () { _$ticketsTable.draw(false); }
            }
        ],
        responsive: {
            details: {
                type: "column"
            }
        },
        columnDefs: [
            {
                targets: 0,
                className: "control",
                defaultContent: "",
                orderable: false
            },
            {
                targets: 1,
                data: "id",
                orderable: false
            },
            {
                targets: 2,
                data: "title",
                orderable: false
            },
            {
                targets: 3,
                data: "email",
                orderable: false,
                render: function (data) {
                    if (data) {
                        return '<a href="mailto:' + data + '">' + data + '</a>';
                    }
                    return '<span class="text-muted">—</span>';
                }
            },
            {
                targets: 4,
                data: "status",
                orderable: false,
                render: function (data) {
                    switch (data) {
                        case 1: return '<span class="badge badge-warning" style="font-size:0.9em;"><i class="fas fa-clock"></i> Chưa duyệt</span>';
                        case 2: return '<span class="badge badge-info" style="font-size:0.9em;"><i class="fas fa-spinner"></i> Đang xử lý</span>';
                        case 3: return '<span class="badge badge-success" style="font-size:0.9em;"><i class="fas fa-check-circle"></i> Đã duyệt</span>';
                        default: return '<span class="badge badge-secondary">N/A</span>';
                    }
                }
            },
            {
                targets: 5,
                data: "imagePath",
                orderable: false,
                render: function (data) {
                    if (data) {
                        return '<a href="' + data + '" target="_blank"><img src="' + data + '" alt="ticket-image" style="max-height:40px; max-width:60px; border-radius:4px;" /></a>';
                    }
                    return '<span class="text-muted">—</span>';
                }
            },
            {
                targets: 6,
                data: "creationTime",
                orderable: false,
                render: function (data) {
                    return moment(data).format("DD/MM/YYYY HH:mm");
                }
            },
            {
                targets: 7,
                data: null,
                orderable: false,
                autoWidth: false,
                defaultContent: "",
                render: function (data, type, row) {
                    return [
                        '<button type="button" class="btn btn-sm bg-success review-ticket mr-1" data-ticket-id="' + row.id + '" data-ticket-title="' + row.title + '" data-ticket-desc="' + (row.description || '').substring(0, 100) + '" data-ticket-status="' + row.status + '" data-ticket-response="' + (row.adminResponse || '') + '">',
                        '    <i class="fas fa-clipboard-check"></i> Duyệt',
                        '</button>',
                        '<button type="button" class="btn btn-sm bg-danger delete-ticket" data-ticket-id="' + row.id + '" data-ticket-title="' + row.title + '">',
                        '    <i class="fas fa-trash"></i> Xóa',
                        '</button>'
                    ].join("");
                }
            }
        ]
    });

    // Open Review Modal
    $(document).on("click", ".review-ticket", function () {
        var $btn = $(this);
        $("#ReviewTicketId").val($btn.data("ticket-id"));
        $("#ReviewTicketTitle").text($btn.data("ticket-title"));
        $("#ReviewTicketDesc").text($btn.data("ticket-desc"));
        $("#ReviewTicketStatus").val($btn.data("ticket-status"));
        $("#ReviewAdminResponse").val($btn.data("ticket-response"));
        $("#ReviewTicketModal").modal("show");
    });

    // Submit Review
    $("#ReviewTicketForm").on("submit", function (e) {
        e.preventDefault();

        var _$modal = $("#ReviewTicketModal");
        var input = {
            id: parseInt($("#ReviewTicketId").val()),
            status: parseInt($("#ReviewTicketStatus").val()),
            adminResponse: $("#ReviewAdminResponse").val()
        };

        abp.ui.setBusy(_$modal);
        _ticketService
            .updateStatus(input)
            .done(function () {
                _$modal.modal("hide");
                abp.notify.success("Đã cập nhật trạng thái ticket thành công!");
                _$ticketsTable.ajax.reload();
            })
            .always(function () {
                abp.ui.clearBusy(_$modal);
            });
    });

    // Delete ticket
    $(document).on("click", ".delete-ticket", function () {
        var ticketId = $(this).attr("data-ticket-id");
        var ticketTitle = $(this).attr("data-ticket-title");

        abp.message.confirm(
            'Bạn có chắc chắn muốn xóa ticket "' + ticketTitle + '"?',
            "Xác nhận xóa",
            function (isConfirmed) {
                if (isConfirmed) {
                    _ticketService
                        .delete({ id: ticketId })
                        .done(function () {
                            abp.notify.info("Đã xóa ticket thành công!");
                            _$ticketsTable.ajax.reload();
                        });
                }
            }
        );
    });

    // Search button
    $(".btn-search").on("click", function () {
        _$ticketsTable.ajax.reload();
    });

    // Search on Enter key
    $(".txt-search").on("keypress", function (e) {
        if (e.which === 13) {
            _$ticketsTable.ajax.reload();
            return false;
        }
    });

    // Reload when status dropdown changes
    $("#SearchStatus").on("change", function () {
        _$ticketsTable.ajax.reload();
    });
})(jQuery);
