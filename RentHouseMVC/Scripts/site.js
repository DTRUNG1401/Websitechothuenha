/* =====================================================================
   RentHouse – JavaScript phía khách
   Lỗi nhập liệu dùng class mặc định của jQuery Validation Unobtrusive
   (input-validation-error, field-validation-error) – kiểu nằm trong theme.css.
   ===================================================================== */
(function ($) {
    'use strict';

    // Ô chọn có data-auto-submit: tự gửi form khi đổi lựa chọn (ô "Sắp xếp")
    $(document).on('change', 'select[data-auto-submit]', function () {
        if (this.form) {
            this.form.submit();
        }
    });

    // Form có data-confirm: hỏi lại trước khi gửi (VD: khách tự hủy lịch hẹn)
    $(document).on('submit', 'form[data-confirm]', function (e) {
        if (!window.confirm($(this).attr('data-confirm'))) {
            e.preventDefault();
        }
    });

    /* ---------- Nhà đã lưu ----------
       Mã nhà lưu trong cookie rh_saved dạng "12-5-3" (lưu sau đứng trước), tối đa 50 nhà.
       Server đọc cookie này ở trang /House/Saved (Helpers/SavedHouses.cs). */
    var SAVED_COOKIE = 'rh_saved';
    var SAVED_MAX = 50;

    function readSaved() {
        var match = document.cookie.match(/(?:^|;\s*)rh_saved=([^;]*)/);
        var ids = [];
        if (!match) {
            return ids;
        }
        match[1].split('-').forEach(function (part) {
            var id = parseInt(part, 10);
            if (id > 0 && ids.indexOf(id) < 0) {
                ids.push(id);
            }
        });
        return ids;
    }

    function writeSaved(ids) {
        var maxAge = ids.length > 0 ? 365 * 24 * 60 * 60 : 0;
        document.cookie = SAVED_COOKIE + '=' + ids.join('-') + '; path=/; max-age=' + maxAge + '; SameSite=Lax';
    }

    function renderSaved() {
        var ids = readSaved();
        $('[data-save-house]').each(function () {
            var saved = ids.indexOf(parseInt(this.getAttribute('data-save-house'), 10)) >= 0;
            var $button = $(this);
            $button.attr('aria-pressed', saved ? 'true' : 'false')
                .toggleClass('is-saved', saved)
                .attr('title', saved ? 'Bỏ lưu nhà' : 'Lưu nhà');
            $button.find('.bi').toggleClass('bi-heart', !saved).toggleClass('bi-heart-fill', saved);
            $button.find('[data-save-label]').text(saved ? 'Đã lưu' : 'Lưu nhà');
        });
        $('[data-saved-count]').text(ids.length).prop('hidden', ids.length === 0);
    }

    $(document).on('click', '[data-save-house]', function (e) {
        e.preventDefault();
        e.stopPropagation();
        var id = parseInt(this.getAttribute('data-save-house'), 10);
        var ids = readSaved();
        var index = ids.indexOf(id);
        if (index >= 0) {
            ids.splice(index, 1);
        } else {
            ids.unshift(id);
            ids = ids.slice(0, SAVED_MAX);
        }
        writeSaved(ids);
        renderSaved();

        // Trang "Nhà đã lưu": bỏ lưu thì ẩn thẻ nhà; hết nhà thì tải lại để hiện thông báo trống
        if (index >= 0) {
            var $item = $(this).closest('[data-saved-page] [data-saved-item]');
            if ($item.length) {
                $item.remove();
                if ($('[data-saved-page] [data-saved-item]').length === 0) {
                    window.location.reload();
                } else {
                    $('[data-saved-page] .results-count strong').text($('[data-saved-page] [data-saved-item]').length);
                }
            }
        }
    });

    renderSaved();

    /* ---------- Thư viện ảnh ở trang chi tiết nhà ---------- */
    $('[data-gallery]').each(function () {
        var $gallery = $(this);
        var $main = $gallery.find('[data-gallery-main]');
        var $thumbs = $gallery.find('[data-gallery-src]');
        var $counter = $gallery.find('[data-gallery-counter]');
        var current = 0;

        function show(index) {
            if ($thumbs.length === 0) {
                return;
            }
            current = (index + $thumbs.length) % $thumbs.length;
            var $thumb = $thumbs.eq(current);
            $main.attr('src', $thumb.attr('data-gallery-src'));
            $thumbs.removeClass('active').attr('aria-pressed', 'false');
            $thumb.addClass('active').attr('aria-pressed', 'true');
            $counter.text((current + 1) + ' / ' + $thumbs.length);
        }

        $thumbs.on('click', function () {
            show($thumbs.index(this));
        });
        $gallery.find('[data-gallery-step]').on('click', function () {
            show(current + parseInt($(this).attr('data-gallery-step'), 10));
        });
        // Phím mũi tên trái / phải khi đang chọn một ảnh nhỏ
        $gallery.on('keydown', '[data-gallery-src]', function (e) {
            if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
                e.preventDefault();
                show(current + (e.key === 'ArrowRight' ? 1 : -1));
                $thumbs.eq(current).trigger('focus');
            }
        });
    });
})(jQuery);
