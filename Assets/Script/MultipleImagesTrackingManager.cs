using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MultipleImagesTrackingManager : MonoBehaviour
{
    [SerializeField] List<GameObject> prefabsToSpawn = new List<GameObject>();
    private ARTrackedImageManager _trackerImageManager;
    private Dictionary<string,GameObject> _arObjects;
    
    void Start()
    {
        _trackerImageManager = GetComponent<ARTrackedImageManager>();
        if(_trackerImageManager == null) return;
        _trackerImageManager.trackedImagesChanged += OnImagesTrackedChanged; // ⚠️ Gunakan += bukan .AddListener()
        _arObjects = new Dictionary<string,GameObject>();
        SetupSceneElements();
    }

    private void SetupSceneElements() 
    {
        foreach(var prefab in prefabsToSpawn)
        {
            var arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name;
            arObject.gameObject.SetActive(false);
            _arObjects.Add(arObject.name, arObject);
        }
    }

    private void OnDestroy()
    {
        _trackerImageManager.trackedImagesChanged -= OnImagesTrackedChanged; // ⚠️ Gunakan -= bukan .RemoveListener()
    }

    private void OnImagesTrackedChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach(var trackedImage in eventArgs.added)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach(var trackedImage in eventArgs.updated)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach(var trackedImage in eventArgs.removed)
        {
            UpdateTrackedImages(trackedImage);
        }
    }

    private void UpdateTrackedImages(ARTrackedImage trackedImage)
    {
        if(trackedImage == null) return;
        if(trackedImage.trackingState is TrackingState.Limited or TrackingState.None)
        {
            _arObjects[trackedImage.referenceImage.name].gameObject.SetActive(false);
            return;
        }
        _arObjects[trackedImage.referenceImage.name].gameObject.SetActive(true);
        _arObjects[trackedImage.referenceImage.name].transform.position = trackedImage.transform.position;
        _arObjects[trackedImage.referenceImage.name].transform.rotation = trackedImage.transform.rotation;
    }

    void Update()
    {
        
    }
}