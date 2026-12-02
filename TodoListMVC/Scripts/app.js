/* =====================================================================
   TodoList – app.js (dùng chung cho mọi trang)
   Lỗi nhập liệu dùng class mặc định của jQuery Validation Unobtrusive
   (input-validation-error, field-validation-error) – kiểu nằm trong theme.css.
   ===================================================================== */
(function ($) {
    'use strict';

    // Form có data-confirm: hỏi lại trước khi gửi (xóa, khóa tài khoản, đặt lại mật khẩu...)
    $(document).on('submit', 'form[data-confirm]', function (e) {
        if (!window.confirm($(this).attr('data-confirm'))) {
            e.preventDefault();
        }
    });

    // Ô chọn có data-auto-submit: tự gửi form khi đổi lựa chọn (mức ưu tiên, sắp xếp)
    $(document).on('change', 'select[data-auto-submit]', function () {
        if (this.form) {
            this.form.submit();
        }
    });

    // Phím tắt "n": đưa con trỏ vào ô thêm nhanh công việc (khi không đang gõ trong ô nhập khác)
    $(document).on('keydown', function (e) {
        if (e.key !== 'n' || e.ctrlKey || e.metaKey || e.altKey) {
            return;
        }
        var tag = (e.target.tagName || '').toLowerCase();
        if (tag === 'input' || tag === 'textarea' || tag === 'select' || e.target.isContentEditable) {
            return;
        }
        var $quick = $('[data-quick-add]');
        if ($quick.length) {
            e.preventDefault();
            $quick.trigger('focus');
        }
    });

    // Thêm nhanh: không gửi khi chưa nhập tên
    $(document).on('submit', '.quick-add', function (e) {
        var $title = $(this).find('[data-quick-add]');
        if ($.trim($title.val()) === '') {
            e.preventDefault();
            $title.trigger('focus');
        }
    });
})(jQuery);
