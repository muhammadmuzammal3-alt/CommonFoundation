import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { machineActions } from "../../../Redux/Actions";
import { machineConstants } from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";

const { COMPONENT_NAME } = machineConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const ImagesTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [images, setImages] = useState([]);

  const showSelection = (id) => {
    let updatedImages = [...images];
    updatedImages.forEach((img) => {
      if (img.id === id) {
        img.selected = !img.selected;
      }
    });
    setImages(updatedImages);

    let updatedmachineImages = [];
    updatedImages.forEach((img) => {
      if (img.selected === true) {
        updatedmachineImages.push(img.filePath);
      }
    });
    props.setMachineImages(updatedmachineImages);
  };

  useEffect(() => {
    const updatedImages = [];
    props.allImages.forEach((img) => {
      if (props.machineImages.includes(img.filePath)) {
        updatedImages.push({ ...img, selected: true });
      } else {
        updatedImages.push({ ...img, selected: false });
      }
    });
    setImages(updatedImages);
    // eslint-disable-next-line
  }, [props.allImages, props.machineImages]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table row pt-3 ml-2 mr-0">
            {images.length > 0 ? (
              images.map((img, index) => {
                return (
                  <div className="image-size" key={index}>
                    <div
                      className="image-container img-border center-image disabled_switch"
                      onClick={() => {
                        if (!props.model.disabled) showSelection(img.id);
                      }}
                      disabled={props.model.disabled}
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
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="button"
                color="success"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
                onClick={() => props.onSubmit()}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  machineImages: state.machine.machineImages,
  allImages: state.machineConfiguration.allMachineConfigurationImages,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setMachineImages: (data) => dispatch(machineActions.setMachineImages(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ImagesTab);
