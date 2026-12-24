// Kayıt yedeğini oyuncunun kendi iCloud'una yazar ve okur (NSUbiquitousKeyValueStore, en çok 1 MB).
#import <Foundation/Foundation.h>
extern "C" {
void KutBulutYaz(const char* s) { if (!s) return; NSUbiquitousKeyValueStore* d = [NSUbiquitousKeyValueStore defaultStore]; [d setString:[NSString stringWithUTF8String:s] forKey:@"kut.yedek"]; [d synchronize]; }
const char* KutBulutOku() { NSUbiquitousKeyValueStore* d = [NSUbiquitousKeyValueStore defaultStore]; [d synchronize]; NSString* v = [d stringForKey:@"kut.yedek"]; return strdup(v ? [v UTF8String] : ""); }
}
