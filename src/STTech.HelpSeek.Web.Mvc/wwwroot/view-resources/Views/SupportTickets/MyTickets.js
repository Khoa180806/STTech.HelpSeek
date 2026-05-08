(function ($) {
    var _ticketService = abp.services.app.supportTicket,
        _$table = $("#MyTicketsTable");

    var _$ticketsTable = _$table.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        listAction: {
            ajaxFunction: _ticketService.getMyTickets,
            inputFilter: function () {
                var filter = {};
                filter.keyword = $("#MySearchKeyword").val();
                var statusVal = $("#MySearchStatus").val();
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
                    return data || '<span class="text-muted">—</span>';
                }
            },
            {
                targets: 4,
                data: "status",
                orderable: false,
                render: function (data) {
                    switch (data) {
                        case 1: return '<span class="badge badge-warning" style="font-size:0.9em;"><i class="fas fa-clock"></i> Chưa duyệt</span>';
                        case 2: return '<span class="badge badge-info" style="font-size:0.9em;"><i class="fas fa-spinner fa-spin"></i> Đang xử lý</span>';
                        case 3: return '<span class="badge badge-success" style="font-size:0.9em;"><i class="fas fa-check-circle"></i> Đã duyệt</span>';
                        default: return '<span class="badge badge-secondary">N/A</span>';
                    }
                }
            },
            {
                targets: 5,
                data: "adminResponse",
                orderable: false,
                render: function (data) {
                    if (data) {
                        return '<div style="max-width:300px;"><span class="text-success"><i class="fas fa-comment-dots"></i></span> ' + data + '</div>';
                    }
                    return '<span class="text-muted"><i class="fas fa-hourglass-half"></i> Chờ phản hồi...</span>';
                }
            },
            {
                targets: 6,
                data: "creationTime",
                orderable: false,
                render: function (data) {
                    return moment(data).format("DD/MM/YYYY HH:mm");
                }
            }
        ]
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
    $("#MySearchStatus").on("change", function () {
        _$ticketsTable.ajax.reload();
    });
})(jQuery);
