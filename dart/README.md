# USB Vendor Lookup API - Dart/Flutter Client

USB Vendor Lookup allows you to identify USB device manufacturers and products by their vendor ID and product ID. It uses the Linux USB ID Repository, which contains thousands of USB vendor and product identifiers.

[![pub package](https://img.shields.io/pub/v/apiverve_usbvendorlookup.svg)](https://pub.dev/packages/apiverve_usbvendorlookup)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

This is the Dart/Flutter client for the [USB Vendor Lookup API](https://apiverve.com/marketplace/usbvendorlookup?utm_source=dart&utm_medium=referral&utm_content=readme).

## Installation

Add this to your `pubspec.yaml`:

```yaml
dependencies:
  apiverve_usbvendorlookup: ^1.2.7
```

Then run:

```bash
dart pub get
# or for Flutter
flutter pub get
```

## Usage

```dart
import 'package:apiverve_usbvendorlookup/apiverve_usbvendorlookup.dart';

void main() async {
  final client = UsbvendorlookupClient('YOUR_API_KEY');

  try {
    final response = await client.execute({
      'vendorid': '05AC',
      'productid': '8290'
    });

    print('Status: ${response.status}');
    print('Data: ${response.data}');
  } catch (e) {
    print('Error: $e');
  }
}
```

## Response

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "vendorId": "05AC",
    "productId": "8290",
    "found": true,
    "vendor": "Apple, Inc.",
    "product": "iPhone"
  }
}
```

## API Reference

- **API Home:** [USB Vendor Lookup API](https://apiverve.com/marketplace/usbvendorlookup?utm_source=dart&utm_medium=referral&utm_content=readme)
- **Documentation:** [docs.apiverve.com/ref/usbvendorlookup](https://docs.apiverve.com/ref/usbvendorlookup?utm_source=dart&utm_medium=referral&utm_content=readme)

## Authentication

All requests require an API key. Get yours at [apiverve.com](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme).

## License

MIT License - see [LICENSE](LICENSE) for details.

---

Built with Dart for [APIVerve](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme)
