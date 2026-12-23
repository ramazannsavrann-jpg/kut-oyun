# Avcı'nın saldırı düğmesi: gerilmiş yay ve ok (kendi çizimimiz)
import cairocffi as c, math, sys
s = c.ImageSurface(c.FORMAT_ARGB32, 128, 128); g = c.Context(s); g.translate(62, 66); g.rotate(-math.pi / 4)
g.set_source_rgb(1, 1, 1); g.set_line_cap(c.LINE_CAP_ROUND); g.set_line_join(c.LINE_JOIN_ROUND)
g.set_line_width(9)                                   # yay: ucu dışa kıvrık
g.move_to(-6, -56); g.curve_to(-8, -44, 4, -40, 12, -28); g.curve_to(20, -16, 20, -8, 17, 0); g.curve_to(20, 8, 20, 16, 12, 28); g.curve_to(4, 40, -8, 44, -6, 56); g.stroke()
g.set_line_width(3.5); g.move_to(-6, -52); g.line_to(-34, 0); g.line_to(-6, 52); g.stroke()   # gerilmiş kiriş
g.set_line_width(6.5); g.move_to(-46, 0); g.line_to(50, 0); g.stroke()                          # ok
g.move_to(68, 0); g.line_to(42, -13); g.line_to(48, 0); g.line_to(42, 13); g.close_path(); g.fill()
g.set_line_width(5)
for x in (-44, -54):
    for y in (-10, 10): g.move_to(x + 4, 0); g.line_to(x - 6, y); g.stroke()
s.write_to_png(sys.argv[1])
