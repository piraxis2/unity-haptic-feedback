#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>

extern "C" {
    void _HapticFeedback_Light() {
        UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
        [generator prepare];
        [generator impactOccurred];
        generator = nil;
    }

    void _HapticFeedback_Medium() {
        UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
        [generator prepare];
        [generator impactOccurred];
        generator = nil;
    }

    void _HapticFeedback_Heavy() {
        UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
        [generator prepare];
        [generator impactOccurred];
        generator = nil;
    }
    
    void _HapticFeedback_Selection() {
        UISelectionFeedbackGenerator *generator = [[UISelectionFeedbackGenerator alloc] init];
        [generator prepare];
        [generator selectionChanged];
        generator = nil;
    }
}
