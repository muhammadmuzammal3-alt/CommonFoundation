import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { machineConfigurationActions } from "../../../Redux/Actions";

const ImagesTab = (props) => {
  const { t } = useTranslation("common");
  const [images, setImages] = useState([]);

  useEffect(() => {
    const updatedImages = [];
    props.allImages.forEach((img) => {
      if (props.machineConfigurationImages.includes(img.filePath)) {
        updatedImages.push({ ...img, selected: true });
      } else {
        updatedImages.push({ ...img, selected: false });
      }
    });
    setImages(updatedImages);
    // eslint-disable-next-line
  }, [props.allImages, props.machineConfigurationImages]);

  const showSelection = (id) => {
    let updatedImages = [...images];
    updatedImages.forEach((img) => {
      if (img.id === id) {
        img.selected = !img.selected;
      }
    });
    setImages(updatedImages);

    let updatedmachineConfigurationImages = [];
    updatedImages.forEach((img) => {
      if (img.selected === true) {
        updatedmachineConfigurationImages.push(img.filePath);
      }
    });
    props.setMachineConfigurationImages(updatedmachineConfigurationImages);
  };

  return (
    <>
      <div className="row pt-3 ml-2 mr-0">
        {images.length > 0 ? (
          images.map((img, index) => {
            return (
              <div className="image-size" key={index}>
                <div
                  className="image-container img-border center-image"
                  onClick={() => {
                    if (!props.model.disabled) showSelection(img.id);
                  }}
                >
                  <img
                    id={index}
                    src={img.url}
                    alt=""
                    width="100%"
                    height="100%"
                    className="image-display"
                  />
                </div>
                {img.selected === true ? (
                  <i className="fas fa-2x fa-check-circle green-color icon-position"></i>
                ) : (
                  ""
                )}
              </div>
            );
          })
        ) : (
          <h3>{t("no_images_message")}</h3>
        )}
      </div>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allImages: state.machineModels.allImages,
  machineConfigurationImages:
    state.machineConfiguration.machineConfigurationImages,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setMachineConfigurationImages: (data) =>
    dispatch(machineConfigurationActions.setMachineConfigurationImages(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ImagesTab);
