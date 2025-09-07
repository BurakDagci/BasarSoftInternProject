import { useEffect, useRef } from 'react';
import { Collection } from 'ol';
import { Translate, Modify } from 'ol/interaction';

const EditController = ({ map, editMode, selectedFeature, featureSource }) => {
    const interactionRef = useRef(null);

    useEffect(() => {
        if (!map) return;

        if (interactionRef.current) {
            map.removeInteraction(interactionRef.current);
            interactionRef.current = null;
        }

        if (!editMode || !selectedFeature) {
            return;
        }

        const selectedFeatures = new Collection([selectedFeature]);
        let newInteraction;

        if (editMode === 'translate') {
            newInteraction = new Translate({
                features: selectedFeatures,
            });
        }
        else if (editMode === 'modify') {
            newInteraction = new Modify({
                source: featureSource,
                features: selectedFeatures,
            });
        }

        if (newInteraction) {
            map.addInteraction(newInteraction);
            interactionRef.current = newInteraction;
        }

        return () => {
            if (map && interactionRef.current) {
                map.removeInteraction(interactionRef.current);
            }
        };
    }, [map, editMode, selectedFeature, featureSource]);

    return null;
};

export default EditController;